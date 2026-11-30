using Microsoft.AspNetCore.Http;
using System;
using System.Collections.Generic;
using System.IO;
using System.Text;
using System.Text.Json; // Reemplaza a Newtonsoft.Json
using System.Threading.Tasks;
using WSPlataforma.Util;
using WSPlataforma.Util.Attributes;

namespace WSPlataforma.Others
{
    /*
     * [MIGRACIÓN NET 10 - LIMPIEZA TECNOLÓGICA]:
     * En NET Framework 4.5.1, los interceptores globales heredaban de `DelegatingHandler` y 
     * sobreescribían `SendAsync` manipulando objetos genéricos `HttpRequestMessage` y `HttpResponseMessage`:
     * 
     * // public class EncryptionHandler : DelegatingHandler {
     * //    protected override async Task<HttpResponseMessage> SendAsync(HttpRequestMessage request, CancellationToken cancellationToken) { ... }
     * // }
     * 
     * ¿Por qué se modificó?
     * En NET 10, la arquitectura cambió al patrón Pipeline. Las intercepciones globales se hacen mediante 
     * Middlewares. Un middleware recibe el `HttpContext` (que encapsula Request y Response en una sola 
     * entidad de alto rendimiento) y un delegado `RequestDelegate` para llamar al siguiente paso del flujo.
     */
    public class EncryptionHandler
    {
        private readonly RequestDelegate _next;

        public EncryptionHandler(RequestDelegate next)
        {
            _next = next;
        }

        public async Task InvokeAsync(HttpContext context)
        {
            if (!AppEnvironment.ShouldEncrypt)
            {
                await _next(context);
                return;
            }

            // ==============================================================
            // FASE 1: DESENCRIPTAR EL REQUEST (ENTRADA)
            // ==============================================================
            if (context.Request.ContentType != null && context.Request.ContentType.Contains("application/json", StringComparison.OrdinalIgnoreCase))
            {
                context.Request.EnableBuffering();

                using (var reader = new StreamReader(context.Request.Body, Encoding.UTF8, leaveOpen: true))
                {
                    var encryptedRequest = await reader.ReadToEndAsync();
                    context.Request.Body.Position = 0;

                    if (!string.IsNullOrWhiteSpace(encryptedRequest))
                    {
                        try
                        {
                            /*
                             * [MIGRACIÓN NET 10 - LIMPIEZA TECNOLÓGICA]:
                             * Se reemplaza Newtonsoft.Json por System.Text.Json
                             * 
                             * // var wrapper = JsonHelper.Deserialize<Dictionary<string, string>>(encryptedRequest);
                             * 
                             * ¿Por qué se modificó?
                             * NET 10 utiliza `System.Text.Json` de manera nativa para obtener un procesamiento 
                             * mucho más rápido, seguro y con menor consumo de memoria.
                             */
                            var wrapper = JsonHelper.Deserialize<Dictionary<string, string>>(encryptedRequest);

                            if (wrapper != null && wrapper.ContainsKey("data"))
                            {
                                var decryptedJson = AesEncryptionHelper.Decrypt(wrapper["data"]);
                                
                                // Si decryptedJson viene rodeado de comillas (como string JSON), lo limpiamos
                                var finalJson = JsonHelper.Deserialize<string>(decryptedJson);

                                var requestBytes = Encoding.UTF8.GetBytes(finalJson ?? decryptedJson);
                                context.Request.Body = new MemoryStream(requestBytes);
                                context.Request.ContentLength = requestBytes.Length;
                            }
                        }
                        catch
                        {
                            // logica por si falla el parseo o desencriptacion
                        }
                    }
                }
            }

            // ==============================================================
            // FASE 2: CAPTURAR EL RESPONSE Y CONTINUAR CON EL CONTROLADOR
            // ==============================================================
            
            /*
             * [MIGRACIÓN NET 10 - LIMPIEZA TECNOLÓGICA]:
             * En NET 4.5.1 simplemente esperábamos el `base.SendAsync` y manipulábamos su `response.Content`.
             * 
             * // var response = await base.SendAsync(request, cancellationToken);
             * 
             * ¿Por qué se modificó?
             * En NET 10, el `context.Response.Body` es un stream de solo escritura que va directo a la red. 
             * Para poder leer y encriptar lo que el controlador escribió antes de enviarlo, necesitamos 
             * reemplazar temporalmente el Body por un MemoryStream, dejar que el controlador escriba ahí, 
             * leerlo, y luego devolver los datos encriptados al stream original de la red.
             */
             
            var originalResponseBodyStream = context.Response.Body;
            using var responseBodyStream = new MemoryStream();
            context.Response.Body = responseBodyStream;

            try
            {
                // Continuar con el pipeline (aquí se ejecuta tu controlador real)
                await _next(context);
            }
            catch
            {
                context.Response.Body = originalResponseBodyStream;
                throw;
            }

            // ==============================================================
            // FASE 3: ENCRIPTAR EL RESPONSE (SALIDA)
            // ==============================================================
            var endpoint = context.GetEndpoint();
            var encryptAttr = endpoint?.Metadata.GetMetadata<EncryptApiAttribute>();

            // Regresamos el flujo al original antes de intentar escribir la respuesta final al cliente
            context.Response.Body = originalResponseBodyStream;

            if (encryptAttr != null)
            {
                responseBodyStream.Position = 0;
                using var responseReader = new StreamReader(responseBodyStream);
                var responseContent = await responseReader.ReadToEndAsync();

                if (!string.IsNullOrEmpty(responseContent))
                {
                    var encrypted = AesEncryptionHelper.Encrypt(responseContent);
                    var finalResponseObj = new { data = encrypted };
                    
                    var finalResponseJson = JsonHelper.Serialize(finalResponseObj);
                    var responseBytes = Encoding.UTF8.GetBytes(finalResponseJson);
                    
                    context.Response.ContentLength = responseBytes.Length;
                    context.Response.ContentType = "application/json";

                    await context.Response.Body.WriteAsync(responseBytes, 0, responseBytes.Length);
                    return;
                }
            }

            // Si el endpoint no requiere encriptación o falló, copiamos la respuesta plana tal cual
            responseBodyStream.Position = 0;
            await responseBodyStream.CopyToAsync(originalResponseBodyStream);
        }
    }
}
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Net;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;
using WSPlataforma.Entities.JwtAuthorizeModel.ViewModel;

namespace WSPlataforma.Others.FiltersAttribute
{
    [AttributeUsage(AttributeTargets.Class | AttributeTargets.Method)]
    public class ValidateUserIdFromTokenAttribute : Attribute, IAsyncAuthorizationFilter
    {
        public async Task OnAuthorizationAsync(AuthorizationFilterContext context)
        {
            string id_user_token = "";

            try
            {
                /*
                 * [MIGRACIÓN NET 10 - LIMPIEZA TECNOLÓGICA]:
                 * La validación criptográfica manual (llave simétrica, ValidateToken, TokenValidationParameters)
                 * fue retirada porque es ejecutada previamente por app.UseAuthentication().
                 * 
                 * En NET Framework 4.5.1, una falta de token provocaba una excepción y caía en el catch.
                 * Aquí validamos explícitamente la autenticación para evitar el bypass de seguridad.
                 */
                var user = context.HttpContext.User;

                if (user == null || user.Identity == null || !user.Identity.IsAuthenticated)
                {
                    SetUnauthorizedResponse(context, "Header o token inválido.");
                    return;
                }

                // 1. Obtener Id del usuario del token desde la memoria (insensible a mayúsculas en el nombre del claim)
                var claimId = user.FindFirst("Id") ?? user.FindFirst("id");
                if (claimId == null || string.IsNullOrWhiteSpace(claimId.Value))
                {
                    SetUnauthorizedResponse(context, "El Token no contiene un identificador de usuario válido.");
                    return;
                }

                id_user_token = claimId.Value;

                // 2. Propiedades candidatas que contienen el ID de usuario en el JSON de entrada
                List<string> posiblesProps = new List<string>
                {
                    "P_NADVISER",
                    "P_USER_ID",
                    "P_NIDUSER",
                    "P_NUSERCODE"
                };

                string id_user_request = "";
                var request = context.HttpContext.Request;

                // Habilitar múltiples lecturas del Body
                request.EnableBuffering();

                // Asegurar que el puntero comience en 0 (vital tras pasar por EncryptionHandler)
                if (request.Body.CanSeek)
                {
                    request.Body.Position = 0;
                }

                string content = "";
                using (var reader = new StreamReader(request.Body, Encoding.UTF8, leaveOpen: true))
                {
                    content = await reader.ReadToEndAsync();
                    request.Body.Position = 0; // Restaurar puntero para el controlador final
                }

                // Si no viene contenido en el Body, se permite continuar la petición (mismo comportamiento base)
                if (string.IsNullOrWhiteSpace(content))
                {
                    return;
                }

                // 3. Parsear JSON con System.Text.Json tolerando variaciones de casing
                using (JsonDocument document = JsonDocument.Parse(content))
                {
                    var root = document.RootElement;

                    if (root.ValueKind == JsonValueKind.Object)
                    {
                        foreach (var prop in posiblesProps)
                        {
                            // Búsqueda insensible a mayúsculas/minúsculas de la propiedad
                            var property = root.EnumerateObject().FirstOrDefault(p =>
                                string.Equals(p.Name, prop, StringComparison.OrdinalIgnoreCase));

                            if (property.Value.ValueKind != JsonValueKind.Undefined &&
                                property.Value.ValueKind != JsonValueKind.Null)
                            {
                                id_user_request = property.Value.ValueKind == JsonValueKind.String
                                    ? property.Value.GetString()
                                    : property.Value.GetRawText();
                                break;
                            }
                        }
                    }
                }

                // Si ninguna de las propiedades de usuario vino en el request, continúa normalmente
                if (string.IsNullOrEmpty(id_user_request))
                {
                    return;
                }

                // 4. Validar coincidencia exacta entre Token y Body
                if (id_user_token.Trim() != id_user_request.Trim())
                {
                    SetUnauthorizedResponse(context, "El Id del usuario en el token no coincide con el Id del usuario en el request.");
                    return;
                }
            }
            catch (Exception ex)
            {
                SetUnauthorizedResponse(context, ex.Message);
            }
        }

        private void SetUnauthorizedResponse(AuthorizationFilterContext context, string message)
        {
            JwtAuthorizeVM jwtAuthorizeVM = new JwtAuthorizeVM
            {
                http_code = HttpStatusCode.Unauthorized,
                smessage = message
            };

            context.Result = new JsonResult(jwtAuthorizeVM)
            {
                StatusCode = StatusCodes.Status401Unauthorized
            };
        }
    }
}
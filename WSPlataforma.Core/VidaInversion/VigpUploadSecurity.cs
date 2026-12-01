using Microsoft.AspNetCore.Http;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using WSPlataforma.Util;

namespace WSPlataforma.Core.VidaInversion
{
    /// <summary>Resultado de validar los adjuntos: contexto de la petición y archivos validados.</summary>
    /// <remarks>Origen: shared-kuntur-backend/WSPlataforma.Util/FileSecurity/UploadSecurityResult.cs.</remarks>
    public class VigpUploadSecurityResult
    {
        public FileUploadRequestContext RequestContext { get; set; }
        public List<FileSecurityFile> SecureFiles { get; set; }
    }

    /// <summary>
    /// Validación de seguridad de adjuntos (nombre, extensión, tamaño, MIME/firma, contenido y límite de intentos) y su log.
    /// </summary>
    /// <remarks>
    /// Origen: shared-kuntur-backend/WSPlataforma.Util/FileSecurity (UploadSecurityCoordinator, HttpPostedFileAdapter,
    /// UploadRateLimiter, UploadSecurityLogger, FileUploadRequestContext.FromCurrentHttpContext). En este repo solo se
    /// habían portado los validadores y la política; aquí va el resto, sin HttpContext estático: el controlador pasa la IP
    /// y la identidad. Mismo orden de validaciones y mismos mensajes que el legado.
    /// </remarks>
    public static class VigpUploadSecurity
    {
        /// <summary>
        /// Valida los adjuntos con la política; lanza <see cref="FileValidationException"/> con el mensaje del legado.
        /// </summary>
        public static VigpUploadSecurityResult ValidateOrThrow(
            List<IFormFile> files,
            IFileValidationPolicy policy,
            string endpointName,
            string userIdentifier,
            string referenceId,
            string clientIp,
            string authenticatedUser)
        {
            if (policy == null)
            {
                throw new FileValidationException("No se encontro la politica de validacion de archivos.");
            }

            if (files == null || files.Count == 0)
            {
                throw new FileValidationException("No se encontró el archivo.");
            }

            var requestContext = new FileUploadRequestContext
            {
                EndpointName = endpointName ?? "Upload",
                UserIdentifier = string.IsNullOrWhiteSpace(userIdentifier)
                    ? (string.IsNullOrWhiteSpace(authenticatedUser) ? "anonymous" : authenticatedUser)
                    : userIdentifier,
                ClientIp = clientIp ?? "unknown",
                CorrelationId = Guid.NewGuid().ToString("N"),
                ReferenceId = referenceId
            };

            // El contexto lee SIZE_IMG, SIZE_DOC y UPLOAD_RATE_LIMIT_* de BD (en el legado, aquí mismo).
            var fileValidationContext = policy.BuildContext();
            fileValidationContext.RequestContext = requestContext;

            var secureFiles = Adapt(files);

            VigpUploadRateLimiter.ValidateOrThrow(fileValidationContext);

            var validators = policy.GetValidators();
            foreach (var file in secureFiles)
            {
                foreach (var validator in validators)
                {
                    validator.Validate(file, fileValidationContext);
                }
            }

            return new VigpUploadSecurityResult
            {
                RequestContext = requestContext,
                SecureFiles = secureFiles
            };
        }

        public static void LogAccepted(string method, VigpUploadSecurityResult validationResult)
        {
            LogControl.save(method, BuildMessage("ACCEPTED", validationResult?.RequestContext, validationResult?.SecureFiles, "Upload validado"), "1");
        }

        public static void LogRejected(string method, VigpUploadSecurityResult validationResult, string reason)
        {
            LogControl.save(method, BuildMessage("REJECTED", validationResult?.RequestContext, validationResult?.SecureFiles, reason), "3");
        }

        /// <summary>Equivalente a HttpPostedFileAdapter.Adapt del legado.</summary>
        private static List<FileSecurityFile> Adapt(List<IFormFile> files)
        {
            var result = new List<FileSecurityFile>();

            foreach (var file in files)
            {
                var originalName = file != null ? file.FileName ?? string.Empty : string.Empty;
                var safeFileName = Path.GetFileName(originalName);

                result.Add(new FileSecurityFile
                {
                    OriginalFileName = originalName,
                    SafeFileName = safeFileName,
                    Extension = Path.GetExtension(safeFileName),
                    ContentLength = file != null ? file.Length : 0,
                    ContentType = file != null ? file.ContentType : string.Empty,
                    PostedFile = file
                });
            }

            return result;
        }

        private static string BuildMessage(string status, FileUploadRequestContext requestContext, IEnumerable<FileSecurityFile> files, string detail)
        {
            var fileList = files == null
                ? string.Empty
                : string.Join(", ", files.Select(x => string.Format("{0}|{1}|{2}|{3}", x.SafeFileName, x.Extension, x.ContentType, x.ContentLength)));

            return string.Format(
                "UPLOAD_SECURITY status:{0} endpoint:{1} user:{2} ip:{3} reference:{4} correlation:{5} detail:{6} files:[{7}]",
                status,
                requestContext != null ? requestContext.EndpointName : "Upload",
                requestContext != null ? requestContext.UserIdentifier : "anonymous",
                requestContext != null ? requestContext.ClientIp : "unknown",
                requestContext != null ? requestContext.ReferenceId : string.Empty,
                requestContext != null ? requestContext.CorrelationId : string.Empty,
                detail ?? string.Empty,
                fileList);
        }
    }

    /// <summary>
    /// Límite de intentos de carga por endpoint + usuario + IP en una ventana fija (en memoria del proceso).
    /// </summary>
    /// <remarks>
    /// Origen: shared-kuntur-backend/WSPlataforma.Util/FileSecurity/UploadRateLimiter.cs (MemoryCache.Default con expiración
    /// absoluta). Aquí un diccionario estático con la misma semántica: la ventana empieza en el primer intento y no se renueva.
    /// </remarks>
    internal static class VigpUploadRateLimiter
    {
        private static readonly Dictionary<string, Bucket> Buckets = new Dictionary<string, Bucket>();
        private static readonly object SyncRoot = new object();

        public static void ValidateOrThrow(FileValidationContext context)
        {
            if (context == null || context.UploadRateLimitSettings == null || !context.UploadRateLimitSettings.IsEnabled)
            {
                return;
            }

            var settings = context.UploadRateLimitSettings;
            if (settings.MaxRequests <= 0 || settings.WindowSeconds <= 0)
            {
                return;
            }

            var requestContext = context.RequestContext ?? new FileUploadRequestContext { EndpointName = "Upload", UserIdentifier = "anonymous", ClientIp = "unknown" };
            var cacheKey = BuildCacheKey(requestContext);
            var now = DateTimeOffset.UtcNow;

            lock (SyncRoot)
            {
                // Limpieza de ventanas vencidas (MemoryCache lo hacía solo).
                foreach (var expired in Buckets.Where(x => x.Value.ExpiresAt <= now).Select(x => x.Key).ToList())
                {
                    Buckets.Remove(expired);
                }

                if (!Buckets.TryGetValue(cacheKey, out var bucket))
                {
                    bucket = new Bucket { ExpiresAt = now.AddSeconds(settings.WindowSeconds) };
                    Buckets[cacheKey] = bucket;
                }

                bucket.Count++;
                if (bucket.Count > settings.MaxRequests)
                {
                    throw new FileValidationException("Se excedio el limite de intentos de carga. Intente nuevamente en unos minutos.");
                }
            }
        }

        private static string BuildCacheKey(FileUploadRequestContext requestContext)
        {
            var userIdentifier = string.IsNullOrWhiteSpace(requestContext.UserIdentifier) ? "anonymous" : requestContext.UserIdentifier.Trim().ToLowerInvariant();
            var clientIp = string.IsNullOrWhiteSpace(requestContext.ClientIp) ? "unknown" : requestContext.ClientIp.Trim().ToLowerInvariant();
            var endpointName = string.IsNullOrWhiteSpace(requestContext.EndpointName) ? "upload" : requestContext.EndpointName.Trim().ToLowerInvariant();

            return string.Format("upload-rate-limit::{0}::{1}::{2}", endpointName, userIdentifier, clientIp);
        }

        private class Bucket
        {
            public int Count { get; set; }
            public DateTimeOffset ExpiresAt { get; set; }
        }
    }
}

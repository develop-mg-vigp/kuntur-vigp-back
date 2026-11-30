using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;
using System;
using System.Linq;
using System.Security.Claims;
using WSPlataforma.Core;
using WSPlataforma.Entities.AuthorizationModel.BindingModel;
using WSPlataforma.Entities.AuthorizationModel.ViewModel;
using WSPlataforma.Entities.JwtAuthorizeModel.ViewModel;
using WSPlataforma.Util;

namespace WSPlataforma.Others.FiltersAttribute
{
    [AttributeUsage(AttributeTargets.Class | AttributeTargets.Method)]
    public class PermissionAuthorizationFilter : Attribute, IAuthorizationFilter
    {
        public void OnAuthorization(AuthorizationFilterContext context)
        {
            try
            {
                if (context == null) return;

                // 1. Omitir si la acción o controlador tiene [AllowAnonymous]
                if (HasAllowAnonymous(context)) return;

                // 2. Verificar si requiere un permiso específico (Acción tiene prioridad sobre Controlador)
                RequirePermissionAttribute permissionAttribute = GetPermissionAttribute(context);
                if (permissionAttribute == null) return; // Si no requiere permiso, continúa la petición

                // 3. Validar cabecera Authorization (Preserva mensaje exacto del código base)
                var authHeader = context.HttpContext.Request.Headers["Authorization"].FirstOrDefault();
                if (string.IsNullOrEmpty(authHeader) || 
                    !authHeader.StartsWith("Bearer ", StringComparison.OrdinalIgnoreCase) || 
                    string.IsNullOrWhiteSpace(authHeader.Substring("Bearer ".Length)))
                {
                    SetUnauthorizedResponse(context, "Header o token invalido.");
                    return;
                }

                /*
                 * [MIGRACIÓN NET 10 - LIMPIEZA TECNOLÓGICA]:
                 * En NET Framework 4.5.1 se ejecutaba aquí 'TryValidateToken' manualmente con la clave secreta.
                 * En NET 10, la validación criptográfica y de expiración ya fue procesada por el middleware 'app.UseAuthentication()'.
                 * Si el token fue alterado o expiró, 'IsAuthenticated' será falso.
                 */
                var user = context.HttpContext.User;
                if (user == null || user.Identity == null || !user.Identity.IsAuthenticated)
                {
                    SetUnauthorizedResponse(context, "Token invalido.");
                    return;
                }

                // 4. Obtener y validar el Claim "Id" (Si falta o es <= 0, el código base retornaba "Token invalido.")
                var userIdClaim = user.FindFirst("Id") ?? user.FindFirst("id");
                if (userIdClaim == null || string.IsNullOrWhiteSpace(userIdClaim.Value) || 
                    !int.TryParse(userIdClaim.Value, out int userId) || userId <= 0)
                {
                    SetUnauthorizedResponse(context, "Token invalido.");
                    return;
                }

                // 5. Validar Permisos en Base de Datos
                AuthorizationCORE core = new AuthorizationCORE();
                PermissionCheckBM permissionCheck = new PermissionCheckBM
                {
                    NUSER_ID = userId,
                    SPERMISSION_CODE = permissionAttribute.PermissionCode
                };

                PermissionCheckVM authResponse = core.CheckUserPermission(permissionCheck);

                if (authResponse == null || authResponse.NAUTHORIZED != 1)
                {
                    var message = authResponse == null || string.IsNullOrWhiteSpace(authResponse.SMESSAGE)
                        ? "No autorizado para acceder al recurso."
                        : authResponse.SMESSAGE;

                    SetForbiddenResponse(context, message);
                }
            }
            catch (Exception ex)
            {
                LogControl.save("PermissionAuthorizationFilter", ex.ToString(), "3");
                SetForbiddenResponse(context, "No autorizado para acceder al recurso.");
            }
        }

        private RequirePermissionAttribute GetPermissionAttribute(AuthorizationFilterContext context)
        {
            // GetEndpoint()?.Metadata.GetMetadata<T>() evalúa de Acción -> Controlador (prioridad exacta a la Acción)
            var endpoint = context.HttpContext.GetEndpoint();
            if (endpoint != null)
            {
                return endpoint.Metadata.GetMetadata<RequirePermissionAttribute>();
            }

            // Respaldo mediante ActionDescriptor si el endpoint no se ha resuelto
            return context.ActionDescriptor.EndpointMetadata
                          .OfType<RequirePermissionAttribute>()
                          .LastOrDefault();
        }

        private bool HasAllowAnonymous(AuthorizationFilterContext context)
        {
            var endpoint = context.HttpContext.GetEndpoint();
            if (endpoint?.Metadata?.GetMetadata<IAllowAnonymous>() != null)
            {
                return true;
            }

            return context.ActionDescriptor.EndpointMetadata
                          .OfType<IAllowAnonymous>()
                          .Any();
        }

        private void SetUnauthorizedResponse(AuthorizationFilterContext context, string message)
        {
            JwtAuthorizeVM response = new JwtAuthorizeVM
            {
                http_code = System.Net.HttpStatusCode.Unauthorized,
                smessage = message
            };

            context.Result = new JsonResult(response)
            {
                StatusCode = StatusCodes.Status401Unauthorized
            };
        }

        private void SetForbiddenResponse(AuthorizationFilterContext context, string message)
        {
            PermissionCheckVM response = new PermissionCheckVM
            {
                NAUTHORIZED = 0,
                NCODE = 403,
                SMESSAGE = message
            };

            context.Result = new JsonResult(response)
            {
                StatusCode = StatusCodes.Status403Forbidden
            };
        }
    }
}
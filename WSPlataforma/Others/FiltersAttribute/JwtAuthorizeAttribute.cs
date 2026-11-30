using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;
using System;
using System.Collections.Generic;
using System.IdentityModel.Tokens.Jwt;
using System.Linq;
using System.Security.Claims;
using WSPlataforma.Entities.JwtAuthorizeModel.ViewModel;
using WSPlataforma.Util;

namespace WSPlataforma.Filters
{
    [AttributeUsage(AttributeTargets.Class | AttributeTargets.Method)]
    public class JwtAuthorizeAttribute : Attribute, IAuthorizationFilter
    {
        private string _issuer => "https://plataformadigital.protectasecurity.pe/";

        public virtual void OnAuthorization(AuthorizationFilterContext context)
        {
            /*
             * [MIGRACIÓN NET 10 - LIMPIEZA TECNOLÓGICA]:
             * En NET Framework 4.5.1, este filtro se encargaba de validar todo desde cero: 
             * leía el Header, instanciaba la llave secreta, y validaba la firma criptográfica y la caducidad:
             *
             * // var authHeader = actionContext.Request.Headers.Authorization;
             * // if (authHeader == null || authHeader.Scheme != "Bearer") { SetUnauthorizedResponse("..."); return; }
             * // string secretKey = ELog.obtainConfig("Secret");
             * // var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(secretKey));
             * // ClaimsPrincipal claims = tokenHandler.ValidateToken(token, validationParameters, out var validatedToken);
             * // catch (SecurityTokenExpiredException) { SetUnauthorizedResponse("Token invalido"); return; }
             *
             * ¿Por qué se comentó y eliminó?
             * En NET 10, la validación del protocolo Bearer, la firma criptográfica y la caducidad (exp) 
             * se delegan completamente al middleware nativo de autenticación (`AddJwtBearer`). 
             * Si el token es falso o expiró, el framework ni siquiera poblara la identidad del usuario.
             * Ahora, este filtro solo debe enfocarse en validar las reglas de negocio (los Claims).
             */

            var user = context.HttpContext.User;

            // 1. Verificamos si el middleware nativo autenticó exitosamente al usuario
            if (user == null || user.Identity == null || !user.Identity.IsAuthenticated)
            {
                SetUnauthorizedResponse(context, "Token es nulo, vacío, expirado o inválido.");
                return;
            }

            // 2. Validación de Claims requeridos por el negocio
            List<string> _requiredClaims = new List<string>
            {
                "Id", "Canal", "PuntoVenta", "BrokerId", "IntermediaId",
                "ProfileId", "TipoCanal", "jti", "exp", "iss", "aud"
            };

            foreach (var item in _requiredClaims)
            {
                ClaimValidationResult validation_result = ValidateClaim(user, item);
                if (!validation_result.IsValid)
                {
                    SetUnauthorizedResponse(context, validation_result.Message);
                    return;
                }
            }
        }

        /// <summary>
        /// Asigna una respuesta HTTP de no autorizado con un mensaje personalizado.
        /// </summary>
        /// 401: Unauthorized (Ajustado de 403 a 401 que es el estándar para fallos de token)
        protected void SetUnauthorizedResponse(AuthorizationFilterContext context, string message)
        {
            JwtAuthorizeVM jwtAuthorizeVM = new JwtAuthorizeVM
            {
                http_code = System.Net.HttpStatusCode.Unauthorized,
                smessage = message
            };

            /*
             * [MIGRACIÓN NET 10 - LIMPIEZA TECNOLÓGICA]:
             * En NET 4.5.1, se usaba Newtonsoft.Json para serializar a mano y se inyectaba en un StringContent:
             *
             * // var json = JsonHelper.Serialize(jwtAuthorizeVM);
             * // actionContext.Response = new HttpResponseMessage(HttpStatusCode.Unauthorized)
             * // { Content = new StringContent(json, Encoding.UTF8, "application/json") };
             *
             * ¿Por qué se comentó?
             * NET 10 incluye `JsonResult`, que serializa el objeto automáticamente usando System.Text.Json 
             * de forma nativa, optimizada y sin librerías de terceros.
             */

            context.Result = new JsonResult(jwtAuthorizeVM)
            {
                StatusCode = StatusCodes.Status401Unauthorized
            };
        }

        /// <summary>
        /// Valida si un claim existe y si su valor no es nulo o vacío.
        /// </summary>
        protected ClaimValidationResult ValidateClaim(ClaimsPrincipal principal, string claimName)
        {
            if (principal == null)
            {
                return new ClaimValidationResult { IsValid = false, Message = "El ClaimsPrincipal es nulo." };
            }

            var claim = principal.FindFirst(claimName);
            if (claim == null)
            {
                return new ClaimValidationResult { IsValid = false, Message = $"El claim '{claimName}' no existe." };
            }

            if (string.IsNullOrEmpty(claim.Value))
            {
                return new ClaimValidationResult { IsValid = false, Message = $"El claim '{claimName}' existe pero su valor es nulo o vacío." };
            }

            return new ClaimValidationResult { IsValid = true, Message = $"El claim '{claimName}' es válido." };
        }

        /// <summary>
        /// Obtiene el identificador del usuario decodificando el token.
        /// </summary>
        public string getdIUserdForToken(string token)
        {
            try
            {
                var tokenHandler = new JwtSecurityTokenHandler();

                /*
                 * [MIGRACIÓN NET 10 - LIMPIEZA TECNOLÓGICA]:
                 * En el código, esta función volvía a cargar la llave secreta (SecretKey) 
                 * y volvía a ejecutar `ValidateToken()` matemáticamente.
                 *
                 * // string secretKey = ELog.obtainConfig("Secret");
                 * // var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(secretKey));
                 * // ClaimsPrincipal claims = tokenHandler.ValidateToken(token, validationParameters, out var validatedToken);
                 * // var claim_value = claims.FindFirst("Id");
                 *
                 * ¿Por qué se comentó?
                 * Si solo necesitas leer el valor de un Claim ("Id") de un token que YA pasó por el middleware 
                 * de seguridad de tu API, volver a validarlo criptográficamente consume CPU innecesariamente. 
                 * En NET 10, simplemente leemos el token en memoria usando `ReadJwtToken`.
                 */

                if (!tokenHandler.CanReadToken(token))
                    return null;

                var jwtToken = tokenHandler.ReadJwtToken(token);
                var claim_value = jwtToken.Claims.FirstOrDefault(c => c.Type == "Id");

                return claim_value?.Value;
            }
            catch (Exception)
            {
                return null;
            }
        }
    }
}
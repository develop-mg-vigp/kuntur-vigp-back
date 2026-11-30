using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;
using Serilog;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Security.Claims;
using System.Text.Json;
using WSPlataforma.Entities.JwtAuthorizeModel.ViewModel;
using WSPlataforma.Util;

namespace WSPlataforma.Others.FiltersAttribute
{
    [AttributeUsage(AttributeTargets.Class | AttributeTargets.Method)]
    public class SecurityValidationAttribute : Attribute, IAuthorizationFilter
    {
        private readonly SecurityUtility _securityUtility = new SecurityUtility();

        public void OnAuthorization(AuthorizationFilterContext context)
        {
            return;

            Guid guid_id = Guid.NewGuid();
            var httpContext = context.HttpContext;
            var request = httpContext.Request;

            try
            {
                // =====================================================================
                // SWITCH 1: VALIDACIÓN DE IP
                // =====================================================================
                string ip_value = _securityUtility.GetRequestIp(httpContext);

                if (IsEnabled("Security_ValidateIp", defaultValue: true))
                {
                    if (string.IsNullOrEmpty(ip_value))
                    {
                        _securityUtility.SetForbiddenResponse(context, "Forbidden, no se encontró IP.");
                        return;
                    }

                    // Si la IP está explícitamente excluida/confiable, salta todo el resto del filtro
                    if (_securityUtility.ValidateExcludesIp(ip_value))
                    {
                        return;
                    }
                }

                // =====================================================================
                // SWITCH 2: VALIDACIÓN DE ORIGIN (CORS / Navegadores)
                // =====================================================================
                string origin = request.Headers["Origin"].FirstOrDefault();

                if (string.IsNullOrWhiteSpace(origin) && request.Headers.ContainsKey("Referer"))
                {
                    var refererUri = new Uri(request.Headers["Referer"].ToString());
                    origin = $"{refererUri.Scheme}://{refererUri.Authority}";
                }

                if (IsEnabled("Security_ValidateOrigin", defaultValue: true))
                {
                    bool hasBearerToken = request.Headers.ContainsKey("Authorization");

                    if (string.IsNullOrWhiteSpace(origin))
                    {
                        // Si no hay Origin, solo bloquear si NO es un GET y tampoco trae Bearer Token (ej. Lambdas/Jobs)
                        if (!HttpMethods.IsGet(request.Method) && !hasBearerToken)
                        {
                            _securityUtility.SetForbiddenResponse(context, "Forbidden, no se encontró Origin.");
                            return;
                        }
                    }
                    else
                    {
                        origin = origin.TrimEnd('/');

                        if (_securityUtility.ValidateWhiteListOrigenRequest(origin))
                        {
                            return;
                        }

                        if (!_securityUtility.ValidateOrigenRequest(origin))
                        {
                            _securityUtility.SetForbiddenResponse(context, "Forbidden, Origin no permitido.");
                            return;
                        }
                    }
                }

                // =====================================================================
                // SWITCH 3: VALIDACIÓN DE AUTENTICACIÓN JWT Y CLAIMS
                // =====================================================================
                var user = httpContext.User;
                string id_user_token = null;

                if (IsEnabled("Security_ValidateToken", defaultValue: true))
                {
                    if (user == null || user.Identity == null || !user.Identity.IsAuthenticated)
                    {
                        _securityUtility.SetUnauthorizedResponse(context, "Token inválido, expirado o firma no reconocida.");
                        return;
                    }

                    // Switch granular para requerir claims internos del negocio
                    if (IsEnabled("Security_ValidateClaims", defaultValue: true))
                    {
                        var requiredClaims = _securityUtility.GetRequiredClaims();
                        foreach (var claimName in requiredClaims)
                        {
                            var result = _securityUtility.ValidateClaim(user, claimName);
                            if (!result.IsValid)
                            {
                                _securityUtility.SetUnauthorizedResponse(context, result.Message);
                                return;
                            }
                        }
                    }

                    var idClaim = user.FindFirst("Id") ?? user.FindFirst("id");
                    id_user_token = idClaim?.Value;
                }

                // =====================================================================
                // SWITCH 4: VALIDACIÓN DE COOKIE (security_token)
                // =====================================================================
                // Soporta el flag histórico 'shouldValidateAccess' o el nuevo 'Security_ValidateCookie'
                bool requireCookie = IsEnabled("Security_ValidateCookie", defaultValue: false) ||
                                     string.Equals(ELog.obtainConfig("shouldValidateAccess"), "true", StringComparison.OrdinalIgnoreCase);

                if (requireCookie)
                {
                    bool tieneCookie = request.Cookies.TryGetValue("security_token", out string cookie_value) &&
                                       !string.IsNullOrWhiteSpace(cookie_value);

                    if (tieneCookie)
                    {
                        CookieSecurityVM cookieSecurity;
                        try
                        {
                            var decryptedJson = AesEncryptionHelper.Decrypt(cookie_value);
                            cookieSecurity = JsonHelper.Deserialize<CookieSecurityVM>(decryptedJson);
                        }
                        catch (Exception ex)
                        {
                            _securityUtility.SetUnauthorizedResponse(context, "Hubo un error al obtener la cookie." + ex.Message);
                            return;
                        }

                        if (!string.IsNullOrEmpty(id_user_token) && id_user_token != cookieSecurity?.user_id)
                        {
                            _securityUtility.SetUnauthorizedResponse(context, "El usuario del JWT Token y la security_token cookie no coinciden.");
                            return;
                        }

                        string userAgent = request.Headers["User-Agent"].ToString();
                        if (cookieSecurity?.user_agent != userAgent)
                        {
                            _securityUtility.SetUnauthorizedResponse(context, "El user agent de la request y la security_token cookie no coinciden.");
                            return;
                        }
                    }
                    else
                    {
                        // Si no vino cookie, permitir si el origen o IP son de confianza (arquitectura proxy)
                        bool esOrigenConfiable = (!string.IsNullOrEmpty(origin) && _securityUtility.ValidateOrigenRequest(origin)) ||
                                                 _securityUtility.ValidateWhiteListOrigenRequest(origin) ||
                                                 _securityUtility.ValidateExcludesIp(ip_value);

                        if (!esOrigenConfiable)
                        {
                            _securityUtility.SetUnauthorizedResponse(context, "Cookie no encontrada.");
                            return;
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                LogControl.save("SecurityValidationAttribute", ex.ToString() + " Guid: " + guid_id, "3");
                _securityUtility.SetExceptionResponse(context, "Ocurrió un error inesperado.");
            }
        }

        /// <summary>
        /// Lee la configuración mediante ELog.obtainConfig. 
        /// Si la clave no existe, asume el defaultValue.
        /// </summary>
        private static bool IsEnabled(string configKey, bool defaultValue)
        {
            string configVal = ELog.obtainConfig(configKey);

            if (string.IsNullOrWhiteSpace(configVal))
            {
                return defaultValue;
            }

            return !string.Equals(configVal.Trim(), "false", StringComparison.OrdinalIgnoreCase);
        }
    }

    // (La clase SecurityUtility se mantiene idéntica a como la tienes)
    public class SecurityUtility
    {
        private string _issuer => "https://plataformadigital.protectasecurity.pe/";

        public string getIssuer() => _issuer;

        public string GetRequestIp(HttpContext context)
        {
            if (context.Request.Headers.TryGetValue("X-Forwarded-For", out var forwarded))
            {
                var ip = forwarded.FirstOrDefault();
                if (!string.IsNullOrEmpty(ip))
                {
                    return ip.Split(',')[0].Trim();
                }
            }

            return context.Connection.RemoteIpAddress?.ToString();
        }

        public bool ValidateExcludesIp(string ip)
        {
            if (string.IsNullOrEmpty(ip)) return false;

            var configIps = ELog.obtainConfig("ListExcludesIp");
            var ips_list = !string.IsNullOrWhiteSpace(configIps)
                ? configIps.Split(new[] { ';' }, StringSplitOptions.RemoveEmptyEntries).Select(x => x.Trim()).ToList()
                : new List<string> { "10.10.1.66" };

            ips_list.Add("10.10.1.56");
            ips_list.Add("172.23.10.38");
            ips_list.Add("172.23.15.40");
            ips_list.Add("127.0.0.1");
            ips_list.Add("::1");

            return ips_list.Contains(ip);
        }

        public bool ValidateWhiteListOrigenRequest(string path)
        {
            if (string.IsNullOrEmpty(path)) return false;

            var paths_list = new List<string>
            {
                "https://quoter-api.acpr.prd.protectasecuritycloud.pe",
                "https://quoter-api.tcvg.prd.protectasecuritycloud.pe"
            };

            return paths_list.Any(item => string.Equals(path, item, StringComparison.OrdinalIgnoreCase));
        }

        public bool ValidateOrigenRequest(string path)
        {
            if (string.IsNullOrEmpty(path)) return false;

            var paths_list = new List<string>
            {
                "https://plataformadigital.protectasecurity.pe",
                "https://plataformadigital.ecom.qas.protectasecuritycloud.pe",
                "https://serviciosqa.protectasecurity.pe",
                "https://serviciosqavl.protectasecurity.pe",
                "https://serviciosncore.protectasecurity.pe",
                "http://localhost:4200"
            };

            string normalizedPath = path.TrimEnd('/');
            return paths_list.Any(item => string.Equals(normalizedPath, item.TrimEnd('/'), StringComparison.OrdinalIgnoreCase));
        }

        public ClaimValidationResult ValidateClaim(ClaimsPrincipal principal, string claimName)
        {
            if (principal == null)
                return new ClaimValidationResult { IsValid = false, Message = "El ClaimsPrincipal es nulo." };

            var claim = principal.FindFirst(claimName);
            if (claim == null)
                return new ClaimValidationResult { IsValid = false, Message = $"El claim '{claimName}' no existe." };

            if (string.IsNullOrEmpty(claim.Value))
                return new ClaimValidationResult { IsValid = false, Message = $"El claim '{claimName}' existe pero su valor es nulo o vacío." };

            return new ClaimValidationResult { IsValid = true, Message = $"El claim '{claimName}' es válido." };
        }

        public List<string> GetRequiredClaims()
        {
            return new List<string>
            {
                "Id", "Canal", "PuntoVenta", "BrokerId", "IntermediaId",
                "ProfileId", "TipoCanal", "jti", "exp", "iss", "aud"
            };
        }

        public void SetUnauthorizedResponse(AuthorizationFilterContext context, string message)
        {
            var response = new JwtAuthorizeVM
            {
                http_code = HttpStatusCode.Unauthorized,
                smessage = message
            };

            context.Result = new JsonResult(response)
            {
                StatusCode = StatusCodes.Status401Unauthorized
            };
        }

        public void SetForbiddenResponse(AuthorizationFilterContext context, string message)
        {
            var response = new JwtAuthorizeVM
            {
                http_code = HttpStatusCode.Forbidden,
                smessage = message
            };

            context.Result = new JsonResult(response)
            {
                StatusCode = StatusCodes.Status403Forbidden
            };
        }

        public void SetExceptionResponse(AuthorizationFilterContext context, string message)
        {
            var response = new JwtAuthorizeVM
            {
                http_code = HttpStatusCode.InternalServerError,
                smessage = message
            };

            context.Result = new JsonResult(response)
            {
                StatusCode = StatusCodes.Status500InternalServerError
            };
        }
    }
}
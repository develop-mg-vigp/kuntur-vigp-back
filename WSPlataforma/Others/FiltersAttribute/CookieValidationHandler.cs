using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;
using System;

namespace WSPlataforma.Others.Handlers
{
    [AttributeUsage(AttributeTargets.Class | AttributeTargets.Method)]
    public class CookieValidationHandler : Attribute, IAuthorizationFilter
    {
        public void OnAuthorization(AuthorizationFilterContext context)
        {
            try
            {
                string response_message = "";

                // 1 & 2. Obtener las cookies de la petición y el valor de seguridad
                if (context.HttpContext.Request.Cookies.TryGetValue("security_token", out string cookieValue) && !string.IsNullOrEmpty(cookieValue))
                {
                    // 3. Validar la cookie
                }
                else
                {
                    // Si no encuentra la cookie termina y retorna 401
                    response_message = "Cookie no encontrada.";

                    context.Result = new ObjectResult(response_message)
                    {
                        StatusCode = StatusCodes.Status401Unauthorized
                    };
                    return;
                }
            }
            catch (Exception ex)
            {
                context.Result = new ObjectResult("Hubo un error al obtener la cookie." + ex.ToString())
                {
                    StatusCode = StatusCodes.Status401Unauthorized
                };
            }
        }
    }
}
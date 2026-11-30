using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Routing;

namespace WSPlataforma
{
    /// <summary>
    /// Configuración de enrutamiento de la aplicación.
    /// </summary>
    public class RouteConfig
    {
        /// <summary>
        /// Registra las rutas en el <see cref="IEndpointRouteBuilder"/>
        /// </summary>
        /// <param name="endpoints">El constructor de endpoints donde se mapearán los controladores y rutas por convención.</param>
        public static void RegisterRoutes(IEndpointRouteBuilder endpoints)
        {
            // Mapeo de controladores basados en atributos
            endpoints.MapControllers();

            // Ruta de respaldo por convención (Default)
            endpoints.MapControllerRoute(
                name: "DefaultApi",
                pattern: "api/{controller}/{id?}"
            );
        }
    }
}
using Microsoft.AspNetCore.Builder;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.OpenApi;
using System;
using System.IO;
using System.Linq;
using System.Reflection;

namespace WSPlataforma
{
    /// <summary>
    /// Configuración de Swagger para la aplicación WSPlataforma.
    /// Contiene la inicialización de servicios y el middleware/UI de Swagger.
    /// </summary>
    public static class SwaggerConfig
    {
        // Cambiado de 'protected' a 'private' para corregir CS1057
        private static string GetXmlCommentsPath()
        {
            var xmlFile = $"{Assembly.GetExecutingAssembly().GetName().Name}.xml";
            return Path.Combine(AppContext.BaseDirectory, xmlFile);
        }

        /// <summary>
        /// Registra los servicios de Swagger y configura el middleware y la UI.
        /// </summary>
        /// <param name="services">Colección de servicios donde se añadirá la configuración de Swagger.</param>
        /// <param name="app">Constructor de la tubería de la aplicación para habilitar el middleware y la UI.</param>
        public static void Register(IServiceCollection services, IApplicationBuilder app)
        {
            // Configuración de servicios de Swagger
            services.AddSwaggerGen(c =>
            {
                c.SwaggerDoc("v1", new OpenApiInfo
                {
                    Title = "WSPlataforma",
                    Version = "v1"
                });

                var xmlPath = GetXmlCommentsPath();
                if (File.Exists(xmlPath))
                {
                    c.IncludeXmlComments(xmlPath);
                }

                // Usar nombres completos en los Schemas
                c.CustomSchemaIds(x => x.FullName);

                // Manejo de acciones en conflicto
                c.ResolveConflictingActions(apiDescriptions => apiDescriptions.First());
            });

            // Habilitar Swagger Middleware y UI
            app.UseSwagger();
            app.UseSwaggerUI(c =>
            {
                c.SwaggerEndpoint("/swagger/v1/swagger.json", "WSPlataforma v1");
            });
        }
    }
}
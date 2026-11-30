namespace WSPlataforma
{
    using Microsoft.AspNetCore.Builder;
    using Microsoft.Extensions.DependencyInjection;
    using System;
    using System.Linq;
    using System.Text.Json;
    using System.Text.Json.Serialization;
    using WSPlataforma.Others;
    using WSPlataforma.Others.ErrorHandling;
    using WSPlataforma.Others.FiltersAttribute;
    using WSPlataforma.Util;

    public static class WebApiConfig
    {
        public static JsonSerializerOptions DefaultJsonOptions => JsonHelper.DefaultOptions;
        public static IServiceCollection AddWebApiServices(this IServiceCollection services)
        {
            var opcionesGlobales = JsonHelper.DefaultOptions;
            opcionesGlobales.Converters.Add(new EmptyStringToNullDateConverter());
            opcionesGlobales.Converters.Add(new NumberToStringConverter());
            opcionesGlobales.Converters.Add(new StringToIntConverter());
            opcionesGlobales.Converters.Add(new StringToNullableIntConverter());
            opcionesGlobales.Converters.Add(new DynamicObjectConverter());
            opcionesGlobales.Converters.Add(new StringToLongConverter());
            opcionesGlobales.Converters.Add(new StringToNullableLongConverter());


            // =========================================================
            // FASE 1: REGISTRO DE SERVICIOS (Antes de builder.Build())
            // =========================================================
            // 2. Configuración de CORS
            var allowedOrigins = ELog.obtainConfig("corsAllowedOrigins");
            string[] originsArray;

            if (string.IsNullOrWhiteSpace(allowedOrigins) || allowedOrigins == "*")
            {
                originsArray = new[] { "*" };
            }
            else
            {
                originsArray = allowedOrigins
                    .Split(new[] { ',' }, StringSplitOptions.RemoveEmptyEntries)
                    .Select(origin => origin.Trim().TrimEnd('/'))
                    .Where(origin => !string.IsNullOrWhiteSpace(origin))
                    .ToArray();
            }

            /* 
             * [MIGRACIÓN NET 10 - LIMPIEZA TECNOLÓGICA]: 
             * En NET Framework 4.5.1:
             * var cors = new EnableCorsAttribute(origins: allowedOrigins, headers: "Content-Type,Authorization", methods: "GET,POST,PUT,DELETE,OPTIONS");
             * cors.SupportsCredentials = true;
             * config.EnableCors(cors);
             * 
             * En NET 10, CORS se gestiona mediante el servicio AddCors y políticas declarativas.
             * SetIsOriginAllowed(origin => true) simula el wildcard '*' permitiendo Credentials de forma segura.
             */
            services.AddCors(options =>
            {
                options.AddPolicy("CorsPolicy", builder =>
                {
                    if (originsArray.Length == 1 && originsArray[0] == "*")
                    {
                        builder.SetIsOriginAllowed(origin => true)
                               .WithHeaders("Content-Type", "Authorization")
                               .WithMethods("GET", "POST", "PUT", "DELETE", "OPTIONS")
                               .AllowCredentials();
                    }
                    else
                    {
                        builder.WithOrigins(originsArray)
                               .WithHeaders("Content-Type", "Authorization")
                               .WithMethods("GET", "POST", "PUT", "DELETE", "OPTIONS")
                               .AllowCredentials();
                    }
                });
            });

            // 3. Registro de Controllers copiando las opciones del JsonHelper
            services.AddControllers(options =>
            {
                options.OutputFormatters.RemoveType<Microsoft.AspNetCore.Mvc.Formatters.StringOutputFormatter>();
                options.Filters.Add(new PermissionAuthorizationFilter());
            })
            .AddJsonOptions(options =>
            {
                options.JsonSerializerOptions.PropertyNamingPolicy = opcionesGlobales.PropertyNamingPolicy;
                options.JsonSerializerOptions.PropertyNameCaseInsensitive = opcionesGlobales.PropertyNameCaseInsensitive;
                options.JsonSerializerOptions.NumberHandling = opcionesGlobales.NumberHandling;
                options.JsonSerializerOptions.AllowTrailingCommas = opcionesGlobales.AllowTrailingCommas;
                options.JsonSerializerOptions.ReadCommentHandling = opcionesGlobales.ReadCommentHandling;
                options.JsonSerializerOptions.DefaultIgnoreCondition = opcionesGlobales.DefaultIgnoreCondition;
                options.JsonSerializerOptions.ReferenceHandler = opcionesGlobales.ReferenceHandler;

                foreach (var converter in opcionesGlobales.Converters)
                {
                    options.JsonSerializerOptions.Converters.Add(converter);
                }
            });

            return services;
        }

        // =========================================================
        // FASE 2: PIPELINE HTTP (Después de builder.Build())
        // =========================================================
        /// <summary>
        /// Configura el pipeline HTTP para la Web API (middlewares y endpoints).
        /// </summary>
        /// <param name="app">Builder de la aplicación donde se configura el pipeline.</param>
        /// <returns>El <see cref="IApplicationBuilder"/> configurado.</returns>
        public static IApplicationBuilder UseWebApiPipeline(this IApplicationBuilder app)
        {
            // 1. Manejo global de excepciones (debe envolver todo el pipeline)
            app.UseGlobalExceptionHandler();

            // 2. Ruteo
            app.UseRouting();

            /* 
             * [MIGRACIÓN NET 10 - LIMPIEZA TECNOLÓGICA]: 
             * // config.MessageHandlers.Insert(0, new CorsMethodsFallbackHandler());
             * El bug de System.Web.Http.Cors que requería este interceptor no existe en ASP.NET Core. 
             * app.UseCors() procesa solicitudes preflight (OPTIONS) nativamente de forma limpia.
             */
            app.UseCors("CorsPolicy");

            /*
             * [MIGRACIÓN NET 10 - LIMPIEZA TECNOLÓGICA]: 
             * // config.MessageHandlers.Add(new EncryptionHandler());
             * Reemplazado por Middleware de ASP.NET Core.
             * Se ubica ANTES de Authentication/Authorization para que cualquier filtro que lea el Body
             * lo reciba ya desencriptado.
             */
            app.UseMiddleware<EncryptionHandler>();

            // 3. Autenticación y Autorización (ORDEN ESTRICTO)
            // UseAuthentication es indispensable para desencriptar el JWT y poblar context.User
            app.UseAuthentication();
            app.UseAuthorization();

            /*
             * [MIGRACIÓN NET 10 - LIMPIEZA TECNOLÓGICA]: 
             * // config.MapHttpAttributeRoutes();
             * // config.Routes.MapHttpRoute(name: "DefaultApi", routeTemplate: "api/{controller}/{id}", defaults: new { id = RouteParameter.Optional });
             * En NET 10 MapControllers registra las rutas por atributos automáticamente, y {id?} equivale a RouteParameter.Optional.
             */
            app.UseEndpoints(endpoints =>
            {
                endpoints.MapControllers();
                endpoints.MapControllerRoute(
                    name: "DefaultApi",
                    pattern: "api/{controller}/{id?}"
                );
            });

            return app;
        }
    }
}
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Diagnostics;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Serilog;
using System;
using System.Diagnostics;
using System.Text.Encodings.Web;
using System.Text.Json;
using System.Threading.Tasks;
using WSPlataforma.Util;

namespace WSPlataforma.Others.ErrorHandling
{
    /// <summary>
    /// Manejo global de excepciones no controladas: las registra en Serilog
    /// y responde al cliente un 500 en formato ProblemDetails (RFC 9457).
    /// </summary>
    public static class GlobalExceptionHandlerExtensions
    {
        private static readonly JsonSerializerOptions LogJsonOptions = new JsonSerializerOptions
        {
            Encoder = JavaScriptEncoder.UnsafeRelaxedJsonEscaping
        };

        public static IApplicationBuilder UseGlobalExceptionHandler(this IApplicationBuilder app)
        {
            bool showDetails = app.ApplicationServices.GetRequiredService<IHostEnvironment>().IsDevelopment();

            return app.UseExceptionHandler(new ExceptionHandlerOptions
            {
                ExceptionHandler = context => HandleAsync(context, showDetails)
            });
        }

        private static Task HandleAsync(HttpContext context, bool showDetails)
        {
            Exception exception = context.Features.Get<IExceptionHandlerFeature>()?.Error;
            string traceId = Activity.Current?.Id ?? context.TraceIdentifier;

            LogException(context, exception, traceId);
            return WriteProblemAsync(context, exception, traceId, showDetails);
        }

        private static void LogException(HttpContext context, Exception exception, string traceId)
        {
            string json = JsonHelper.Serialize(new
            {
                timestamp = DateTimeOffset.Now,
                level = "ERROR",
                traceId,
                method = context.Request.Method,
                path = context.Request.Path.Value,
                exceptionType = exception?.GetType().FullName,
                message = exception?.Message,
                detail = exception?.ToString()
            }, LogJsonOptions);

            Log.Error("{ErrorData}", json);
        }

        private static Task WriteProblemAsync(HttpContext context, Exception exception, string traceId, bool showDetails)
        {
            var problem = new ProblemDetails
            {
                Status = StatusCodes.Status500InternalServerError,
                Title = "Ocurrió un error inesperado al procesar la solicitud.",
                Detail = showDetails
                    ? exception?.ToString()
                    : "Si el problema persiste, comuníquese con soporte indicando el traceId.",
                Instance = context.Request.Path
            };
            problem.Extensions["traceId"] = traceId;

            return Results.Problem(problem).ExecuteAsync(context);
        }
    }
}
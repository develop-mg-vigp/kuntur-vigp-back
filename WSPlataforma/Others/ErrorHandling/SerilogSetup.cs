using Serilog;
using System;
using System.IO;
using WSPlataforma.Util;

namespace WSPlataforma.Others.ErrorHandling
{
    public static class SerilogSetup
    {
        public static void Configure()
        {
            try
            {
                string logPath = ResolveLogPath();

                // Asegurar que el directorio físico exista
                if (!Directory.Exists(logPath))
                {
                    Directory.CreateDirectory(logPath);
                }

                string filePath = Path.Combine(logPath, "global-diag-.log");

                Log.Logger = new LoggerConfiguration()
                    // 1. CAMBIAR A Information (o Debug) para que acepte tus logs de tokens
                    .MinimumLevel.Information()
                    .Enrich.FromLogContext()
                    // 2. Escribir en archivo rotativo con fecha
                    .WriteTo.File(
                        path: filePath,
                        rollingInterval: RollingInterval.Day,
                        retainedFileCountLimit: 60,
                        shared: true,
                        flushToDiskInterval: TimeSpan.FromSeconds(1), // Escribe de inmediato a disco
                        outputTemplate: "[{Timestamp:HH:mm:ss} {Level:u3}] {Message:lj}{NewLine}{Exception}"
                    )
                    // 3. Escribir en la consola para ver los logs en vivo
                    .WriteTo.Console()
                    .CreateLogger();

                // Imprimir en consola la ruta física real donde quedó guardando
                Console.WriteLine($"[Serilog] Guardando logs en: {logPath}");
                Log.Information("=== SERILOG INICIALIZADO CORRECTAMENTE EN: {Path} ===", logPath);
            }
            catch (Exception ex)
            {
                Console.Error.WriteLine($"[Serilog] No se pudo inicializar: {ex}");
            }
        }

        private static string ResolveLogPath()
        {
            string path = ELog.obtainConfig("pathMain3");
            if (string.IsNullOrWhiteSpace(path)) path = ELog.obtainConfig("pathMain");
            if (string.IsNullOrWhiteSpace(path)) path = Path.Combine(AppContext.BaseDirectory, "logs");

            return path.Trim().TrimEnd('/', '\\') + Path.DirectorySeparatorChar;
        }
    }
}
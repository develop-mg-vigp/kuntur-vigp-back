using Serilog;
using Serilog.Core;
using Serilog.Formatting.Compact;
using System;
using System.IO;
using System.Threading;
using WSPlataforma.Util;

namespace WSPlataforma.Others.Logging
{
    /// <summary>
    /// Logger Serilog independiente para el flujo UpdateStatusQuotationVidaLey.
    /// No reemplaza ni depende de Log.Logger global: escribe su propio archivo JSON (una línea por evento)
    /// con propiedades estructuradas (NroCotizacion, NidProc, Paso, ElapsedMs) para su consulta y envío a herramientas de observabilidad.
    /// Nunca interrumpe el flujo: si no se puede inicializar, los eventos se descartan.
    /// </summary>
    public static class VidaLeyFlowLog
    {
        private const string Flujo = "UpdateStatusQuotationVidaLey";

        private static readonly Lazy<ILogger> _logger = new Lazy<ILogger>(Create, LazyThreadSafetyMode.ExecutionAndPublication);

        public static ILogger For(string nroCotizacion, string nidProc)
        {
            return _logger.Value
                .ForContext("NroCotizacion", nroCotizacion)
                .ForContext("NidProc", nidProc);
        }

        private static ILogger Create()
        {
            try
            {
                string filePath = Path.Combine(ResolveLogPath(), "updstatus-vl-.json");

                return new LoggerConfiguration()
                    .MinimumLevel.Information()
                    .Enrich.WithProperty("Application", "WSPlataforma")
                    .Enrich.WithProperty("Flujo", Flujo)
                    .Enrich.WithProperty("MachineName", Environment.MachineName)
                    .WriteTo.File(
                        new CompactJsonFormatter(),
                        filePath,
                        rollingInterval: RollingInterval.Day,
                        retainedFileCountLimit: 30,
                        fileSizeLimitBytes: 100 * 1024 * 1024,
                        rollOnFileSizeLimit: true,
                        shared: true)
                    .CreateLogger();
            }
            catch (Exception ex)
            {
                Console.Error.WriteLine($"[VidaLeyFlowLog] No se pudo inicializar: {ex}");
                return Logger.None;
            }
        }

        private static string ResolveLogPath()
        {
            string path = ELog.obtainConfig("logPathVidaLey");
            if (string.IsNullOrWhiteSpace(path))
            {
                string pathMain = ELog.obtainConfig("pathMain");
                path = string.IsNullOrWhiteSpace(pathMain)
                    ? Path.Combine(AppContext.BaseDirectory, "logs", "vidaley")
                    : Path.Combine(pathMain.Trim(), "vidaley");
            }

            return path.Trim().TrimEnd('/', '\\') + Path.DirectorySeparatorChar;
        }
    }
}

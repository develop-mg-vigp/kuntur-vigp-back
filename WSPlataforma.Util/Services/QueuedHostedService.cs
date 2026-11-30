using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using System;
using System.Threading;
using System.Threading.Tasks;

namespace WSPlataforma.Util.Services
{
    public class QueuedHostedService : BackgroundService
    {
        private readonly IBackgroundTaskQueue _taskQueue;
        private readonly IServiceProvider _serviceProvider;
        private readonly ILogger<QueuedHostedService> _logger;

        public QueuedHostedService(
            IBackgroundTaskQueue taskQueue,
            IServiceProvider serviceProvider,
            ILogger<QueuedHostedService> logger)
        {
            _taskQueue = taskQueue;
            _serviceProvider = serviceProvider;
            _logger = logger;
        }

        protected override async Task ExecuteAsync(CancellationToken stoppingToken)
        {
            while (!stoppingToken.IsCancellationRequested)
            {
                try
                {
                    var workItem = await _taskQueue.DequeueAsync(stoppingToken);

                    // Ejecución desacoplada con límite de tiempo máximo (ej: 3 minutos)
                    _ = Task.Run(async () =>
                    {
                        using var ctsTimeout = new CancellationTokenSource(TimeSpan.FromMinutes(3));
                        using var linkedCts = CancellationTokenSource.CreateLinkedTokenSource(stoppingToken, ctsTimeout.Token);

                        try
                        {
                            await workItem(_serviceProvider, linkedCts.Token).ConfigureAwait(false);
                        }
                        catch (OperationCanceledException) when (ctsTimeout.IsCancellationRequested)
                        {
                            LogControl.save("BackgroundWorker", "La tarea excedió el tiempo límite de 3 minutos y fue cancelada.", "3");
                        }
                        catch (Exception ex)
                        {
                            LogControl.save("BackgroundWorker", $"Error no controlado en tarea de fondo: {ex}", "3");
                        }
                    }, stoppingToken);
                }
                catch (OperationCanceledException)
                {
                    break;
                }
                catch (Exception ex)
                {
                    LogControl.save("BackgroundWorker", $"Fallo en el bucle principal de la cola: {ex}", "3");
                }
            }
        }
    }
}
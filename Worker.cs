using ETLVentasWorker.Interfaces;

namespace ETLVentasWorker
{
    public class Worker : BackgroundService
    {
        private readonly ILogger<Worker> _logger;
        private readonly IExtractor _extractor;
        private readonly IStagingLoader _stagingLoader;

        public Worker(
            ILogger<Worker> logger,
            IExtractor extractor,
            IStagingLoader stagingLoader)
        {
            _logger = logger;
            _extractor = extractor;
            _stagingLoader = stagingLoader;
        }

        protected override async Task ExecuteAsync(CancellationToken stoppingToken)
        {
            _logger.LogInformation("=======================================");
            _logger.LogInformation("INICIANDO ETL DE VENTAS");
            _logger.LogInformation("=======================================");

            try
            {
                var datos = await _extractor.ExtractAsync();

                _logger.LogInformation("Extracción completada correctamente.");

                _logger.LogInformation($"Total clientes: {datos.Clientes.Count}");
                _logger.LogInformation($"Total productos: {datos.Productos.Count}");
                _logger.LogInformation($"Total pedidos: {datos.Pedidos.Count}");
                _logger.LogInformation($"Total detalles: {datos.Detalles.Count}");

                await _stagingLoader.CargarStagingAsync(datos);

                _logger.LogInformation("Datos cargados en las tablas Staging.");
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Ocurrió un error durante el ETL.");
            }
        }
    }
}
using CsvHelper;
using ETLVentasWorker.Interfaces;
using ETLVentasWorker.Models;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;
using System.Globalization;

namespace ETLVentasWorker.Extractors
{
    public class CsvExtractor : IExtractor
    {
        private readonly IConfiguration _configuration;
        private readonly ILogger<CsvExtractor> _logger;

        public CsvExtractor(
            IConfiguration configuration,
            ILogger<CsvExtractor> logger)
        {
            _configuration = configuration;
            _logger = logger;
        }



        public Task<ETLData> ExtractAsync()
        {
            _logger.LogInformation("==================================");
            _logger.LogInformation("INICIANDO EXTRACCIÓN DE ARCHIVOS");
            _logger.LogInformation("==================================");


            ETLData datos = new ETLData();


            datos.Clientes = LeerClientes();

            datos.Productos = LeerProductos();

            datos.Pedidos = LeerPedidos();

            datos.Detalles = LeerDetallePedidos();



            _logger.LogInformation("----------------------------------");
            _logger.LogInformation($"Clientes leídos: {datos.Clientes.Count}");
            _logger.LogInformation($"Productos leídos: {datos.Productos.Count}");
            _logger.LogInformation($"Pedidos leídos: {datos.Pedidos.Count}");
            _logger.LogInformation($"Detalle de pedidos leídos: {datos.Detalles.Count}");
            _logger.LogInformation("----------------------------------");


            _logger.LogInformation("==================================");
            _logger.LogInformation("EXTRACCIÓN FINALIZADA");
            _logger.LogInformation("==================================");


            return Task.FromResult(datos);
        }



        // ==========================
        // CLIENTES
        // ==========================
        private List<Cliente> LeerClientes()
        {
            var ruta = _configuration["CsvSettings:CustomersFile"]
                ?? throw new Exception("No existe la ruta de customers.csv");


            using var reader = new StreamReader(ruta);

            using var csv = new CsvReader(reader, CultureInfo.InvariantCulture);


            return csv.GetRecords<Cliente>().ToList();
        }



        // ==========================
        // PRODUCTOS
        // ==========================
        private List<Producto> LeerProductos()
        {
            var ruta = _configuration["CsvSettings:ProductsFile"]
                ?? throw new Exception("No existe la ruta de products.csv");


            using var reader = new StreamReader(ruta);

            using var csv = new CsvReader(reader, CultureInfo.InvariantCulture);


            return csv.GetRecords<Producto>().ToList();
        }



        // ==========================
        // PEDIDOS
        // ==========================
        private List<Pedido> LeerPedidos()
        {
            var ruta = _configuration["CsvSettings:OrdersFile"]
                ?? throw new Exception("No existe la ruta de orders.csv");


            using var reader = new StreamReader(ruta);

            using var csv = new CsvReader(reader, CultureInfo.InvariantCulture);


            return csv.GetRecords<Pedido>().ToList();
        }



        // ==========================
        // DETALLE PEDIDOS
        // ==========================
        private List<DetallePedido> LeerDetallePedidos()
        {
            var ruta = _configuration["CsvSettings:OrderDetailsFile"]
                ?? throw new Exception("No existe la ruta de order_details.csv");


            using var reader = new StreamReader(ruta);

            using var csv = new CsvReader(reader, CultureInfo.InvariantCulture);


            return csv.GetRecords<DetallePedido>().ToList();
        }

    }
}
using ETLVentasWorker.Interfaces;
using ETLVentasWorker.Models;
using Microsoft.Data.SqlClient;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;

namespace ETLVentasWorker.Staging
{
    public class StagingLoader : IStagingLoader
    {
        private readonly IConfiguration _configuration;
        private readonly ILogger<StagingLoader> _logger;

        public StagingLoader(
            IConfiguration configuration,
            ILogger<StagingLoader> logger)
        {
            _configuration = configuration;
            _logger = logger;
        }

        public async Task CargarStagingAsync(ETLData datos)
        {
            string conexion = _configuration.GetConnectionString("VentasDB")!;

            using SqlConnection cn = new SqlConnection(conexion);

            await cn.OpenAsync();

            await CargarClientes(cn, datos.Clientes);
            await CargarProductos(cn, datos.Productos);
            await CargarPedidos(cn, datos.Pedidos);
            await CargarDetalle(cn, datos.Detalles);

            _logger.LogInformation("Carga a Staging finalizada.");
        }

        private async Task CargarClientes(SqlConnection cn, List<Cliente> clientes)
        {
            foreach (var c in clientes)
            {
                SqlCommand cmd = new SqlCommand(
                    @"INSERT INTO StgClientes
                    (CustomerID,FirstName,LastName,Email,Phone,City,Country)
                    VALUES
                    (@CustomerID,@FirstName,@LastName,@Email,@Phone,@City,@Country)", cn);

                cmd.Parameters.AddWithValue("@CustomerID", c.CustomerID);
                cmd.Parameters.AddWithValue("@FirstName", c.FirstName);
                cmd.Parameters.AddWithValue("@LastName", c.LastName);
                cmd.Parameters.AddWithValue("@Email", c.Email);
                cmd.Parameters.AddWithValue("@Phone", c.Phone);
                cmd.Parameters.AddWithValue("@City", c.City);
                cmd.Parameters.AddWithValue("@Country", c.Country);

                await cmd.ExecuteNonQueryAsync();
            }

            _logger.LogInformation($"Clientes cargados: {clientes.Count}");
        }

        private async Task CargarProductos(SqlConnection cn, List<Producto> productos)
        {
            foreach (var p in productos)
            {
                SqlCommand cmd = new SqlCommand(
                    @"INSERT INTO StgProductos
                    (ProductID,ProductName,Category,Price,Stock)
                    VALUES
                    (@ProductID,@ProductName,@Category,@Price,@Stock)", cn);

                cmd.Parameters.AddWithValue("@ProductID", p.ProductID);
                cmd.Parameters.AddWithValue("@ProductName", p.ProductName);
                cmd.Parameters.AddWithValue("@Category", p.Category);
                cmd.Parameters.AddWithValue("@Price", p.Price);
                cmd.Parameters.AddWithValue("@Stock", p.Stock);

                await cmd.ExecuteNonQueryAsync();
            }

            _logger.LogInformation($"Productos cargados: {productos.Count}");
        }

        private async Task CargarPedidos(SqlConnection cn, List<Pedido> pedidos)
        {
            foreach (var p in pedidos)
            {
                SqlCommand cmd = new SqlCommand(
                    @"INSERT INTO StgPedidos
                    (OrderID,CustomerID,OrderDate,Status)
                    VALUES
                    (@OrderID,@CustomerID,@OrderDate,@Status)", cn);

                cmd.Parameters.AddWithValue("@OrderID", p.OrderID);
                cmd.Parameters.AddWithValue("@CustomerID", p.CustomerID);
                cmd.Parameters.AddWithValue("@OrderDate", p.OrderDate);
                cmd.Parameters.AddWithValue("@Status", p.Status);

                await cmd.ExecuteNonQueryAsync();
            }

            _logger.LogInformation($"Pedidos cargados: {pedidos.Count}");
        }

        private async Task CargarDetalle(SqlConnection cn, List<DetallePedido> detalles)
        {
            foreach (var d in detalles)
            {
                SqlCommand cmd = new SqlCommand(
                    @"INSERT INTO StgDetallePedidos
                    (OrderID,ProductID,Quantity,TotalPrice)
                    VALUES
                    (@OrderID,@ProductID,@Quantity,@TotalPrice)", cn);

                cmd.Parameters.AddWithValue("@OrderID", d.OrderID);
                cmd.Parameters.AddWithValue("@ProductID", d.ProductID);
                cmd.Parameters.AddWithValue("@Quantity", d.Quantity);
                cmd.Parameters.AddWithValue("@TotalPrice", d.TotalPrice);

                await cmd.ExecuteNonQueryAsync();
            }

            _logger.LogInformation($"Detalles cargados: {detalles.Count}");
        }
    }
}
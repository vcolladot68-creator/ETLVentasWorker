using ETLVentasWorker.Interfaces;
using ETLVentasWorker.Models;
using Microsoft.
    Data.SqlClient;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;

namespace ETLVentasWorker.Loaders
{
    public class SqlLoader : ILoader
    {
        private readonly IConfiguration _configuration;
        private readonly ILogger<SqlLoader> _logger;

        public SqlLoader(
            IConfiguration configuration,
            ILogger<SqlLoader> logger)
        {
            _configuration = configuration;
            _logger = logger;
        }


        public async Task LoadAsync(ETLData datos)
        {
            string connectionString =
                _configuration.GetConnectionString("VentasDB");


            using SqlConnection connection = new(connectionString);

            await connection.OpenAsync();


            _logger.LogInformation("==================================");
            _logger.LogInformation("INICIANDO CARGA AL DATA WAREHOUSE");
            _logger.LogInformation("==================================");


            await CargarClientes(connection, datos.Clientes);

            await CargarProductos(connection, datos.Productos);


            _logger.LogInformation("Carga finalizada correctamente.");
        }



        private async Task CargarClientes(
            SqlConnection connection,
            List<Cliente> clientes)
        {

            foreach (var cliente in clientes)
            {
                string sql = @"
                INSERT INTO DimCliente
                (
                    ClienteID,
                    Nombre,
                    Apellido,
                    Email,
                    Ciudad,
                    Pais
                )
                VALUES
                (
                    @ClienteID,
                    @Nombre,
                    @Apellido,
                    @Email,
                    @Ciudad,
                    @Pais
                )";


                using SqlCommand cmd =
                    new(sql, connection);


                cmd.Parameters.AddWithValue(
                    "@ClienteID",
                    cliente.CustomerID);

                cmd.Parameters.AddWithValue(
                    "@Nombre",
                    cliente.FirstName ?? "");

                cmd.Parameters.AddWithValue(
                    "@Apellido",
                    cliente.LastName ?? "");

                cmd.Parameters.AddWithValue(
                    "@Email",
                    cliente.Email ?? "");

                cmd.Parameters.AddWithValue(
                    "@Ciudad",
                    cliente.City ?? "");

                cmd.Parameters.AddWithValue(
                    "@Pais",
                    cliente.Country ?? "");


                await cmd.ExecuteNonQueryAsync();
            }


            _logger.LogInformation(
                $"Clientes insertados: {clientes.Count}");
        }




        private async Task CargarProductos(
            SqlConnection connection,
            List<Producto> productos)
        {

            foreach (var producto in productos)
            {

                string sql = @"
                INSERT INTO DimProducto
                (
                    ProductoID,
                    NombreProducto,
                    Categoria,
                    PrecioLista
                )
                VALUES
                (
                    @ProductoID,
                    @NombreProducto,
                    @Categoria,
                    @PrecioLista
                )";


                using SqlCommand cmd =
                    new(sql, connection);



                cmd.Parameters.AddWithValue(
                    "@ProductoID",
                    producto.ProductID);


                cmd.Parameters.AddWithValue(
                    "@NombreProducto",
                    producto.ProductName ?? "");


                cmd.Parameters.AddWithValue(
                    "@Categoria",
                    producto.Category ?? "");


                cmd.Parameters.AddWithValue(
                    "@PrecioLista",
                    producto.Price);



                await cmd.ExecuteNonQueryAsync();

            }


            _logger.LogInformation(
                $"Productos insertados: {productos.Count}");
        }

    }
}
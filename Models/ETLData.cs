namespace ETLVentasWorker.Models
{
    public class ETLData
    {
        public List<Cliente> Clientes { get; set; } = new();

        public List<Producto> Productos { get; set; } = new();

        public List<Pedido> Pedidos { get; set; } = new();

        public List<DetallePedido> Detalles { get; set; } = new();
    }
}
namespace ETLVentasWorker.Models
{
    public class Pedido
    {
        public int OrderID { get; set; }

        public int CustomerID { get; set; }

        public DateTime OrderDate { get; set; }

        public string Status { get; set; } = string.Empty;
    }
}
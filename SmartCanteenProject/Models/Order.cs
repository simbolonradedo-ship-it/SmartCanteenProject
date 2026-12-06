
namespace SmartCanteenProject.Models
{
    public class Order
    {
        public int OrderId { get; set; }

        public DateTime OrderDate { get; set; }

        public decimal TotalAmount { get; set; }

        public string Status { get; set; } = "Pending";

        public List<OrderDetail> Details { get; set; } = new List<OrderDetail>();
    }

    public class OrderDetail
    {
        public int DetailId { get; set; }

        public int MenuId { get; set; }

        public string MenuName { get; set; } = string.Empty;

        public int Quantity { get; set; }

        public decimal Subtotal { get; set; }
    }
}


namespace SmartCanteenProject.Models
{
    public class CartItem
    {
        public int MenuId { get; set; }

        public string MenuName { get; set; } = string.Empty;

        public decimal Price { get; set; }

        public int Quantity { get; set; }

        public decimal Subtotal
        {
            get { return Price * Quantity; }
        }
    }
}

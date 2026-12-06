
namespace SmartCanteenProject.Models
{
    public class MenuItem
    {
        public int MenuId { get; set; }
        public int CategoryId { get; set; }
        public string MenuName { get; set; } = string.Empty;
        public decimal Price { get; set; }
        public string CategoryName { get; set; } = string.Empty;
    }
}

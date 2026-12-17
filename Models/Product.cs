using Microsoft.EntityFrameworkCore;

namespace FoodDeliveryShop.Models
{
    public class Product
    {
        public int ProductID { get; set; }
        public string? Name { get; set; }
        public string? Description { get; set; }

        [Precision(18, 2)]
        public decimal Price { get; set; }

        public string? Category { get; set; }
    }
}

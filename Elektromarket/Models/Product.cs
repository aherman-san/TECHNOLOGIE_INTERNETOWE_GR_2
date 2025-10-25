namespace Elektromarket.Models
{
    public class Product : BaseModel
    {
        public int CategoryId { get; set; }
        public string Name { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;
        public decimal Price { get; set; }
        public int Stock { get; set; }
        public int Note { get; set; }
        public string Color { get; set; } = string.Empty;
        public bool IsPromoted { get; set; }

    }
}

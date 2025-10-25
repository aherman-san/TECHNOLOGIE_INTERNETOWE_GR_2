namespace Elektromarket.DTOS
{
    public class MiniProductDto
    {
        public int Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public string DisplayPrice { get; set; } = string.Empty;
    }

    public class CategoryDto
    {
        public int Id { get; set; }
        public string Name { get; set; } = string.Empty;
    }
}

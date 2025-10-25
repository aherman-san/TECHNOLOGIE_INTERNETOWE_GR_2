using Elektromarket.DTOS;
using Elektromarket.Models;

namespace Elektromarket.Mappers
{
    public static class Mapper
    {
        public static CategoryDto ToCategoryDto(this Category category)
        {
            return new CategoryDto
            {
                Id = category.Id,
                Name = category.Name,
            };
        }

        public static MiniProductDto ToMiniProductDto(this Product product)
        {
            return new MiniProductDto
            {
                Id = product.Id,
                Name = product.Name.Length >= 100 ? $"{product.Name.Substring(0, 100)} ..." : product.Name,
                DisplayPrice = $"{product.Price.ToString("#0.00")} zł"
            };
        }
    }
}

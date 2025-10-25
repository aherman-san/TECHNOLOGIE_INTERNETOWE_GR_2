using Elektromarket.DTOS;
using Elektromarket.Mappers;
using Elektromarket.Models;

namespace Elektromarket.Services;

public class MarketService : IMarketService
{
    private readonly List<Category> _dbCategories = new List<Category>();
    private readonly List<Product> _dbProducts = new List<Product>();

    public MarketService()
    {
        _dbCategories = CreateCategories();
        _dbProducts = CreateProducts();
    }


    private List<Category> CreateCategories()
    {
        return new List<Category>
        {
            new Category { Id = 1, Name = "Telewizory", CreatedAt = DateTime.Now },
            new Category { Id = 2, Name = "AGD", CreatedAt = DateTime.Now },
            new Category { Id = 3, Name = "Smartfony", CreatedAt = DateTime.Now },
            new Category { Id = 4, Name = "Laptopy", CreatedAt = DateTime.Now },
            new Category { Id = 5, Name = "Drony", CreatedAt = DateTime.Now },
            new Category { Id = 6, Name = "Akcesoria komputerowe", CreatedAt = DateTime.Now },
        };
    }

    private List<Product> CreateProducts()
    {
        return new List<Product>
        {
            new Product
            {
                Id = 1,
                Name = "SAMSUNG 55U8072F 4K UHD DVB-T2 TIZEN TV",
                CategoryId = 1,
                Description = "Przekątna ekranu: 55', Rozdzielczość: 3840 x 2160, Częstotliwość odświeżania: 60Hz, DVB-T2, Funkcja Adaptacji Dźwięku, Upłynniacz Ruchu",
                Price = 1499.00m,
                Stock = 5,
                Note = 2,
                Color = "czarny",
                IsPromoted = true,
            },
        };
    }

    // Metoda dostarczająca wszystkie kategorie
    public async Task<CategoryDto[]> GetCategoriesAsync()
    {
        await Task.Delay(1000);
        return _dbCategories
            .OrderBy(c => c.Name)
            .Select(c => c.ToCategoryDto())
            .ToArray();
    }



}

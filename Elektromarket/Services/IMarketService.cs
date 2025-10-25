using Elektromarket.DTOS;

namespace Elektromarket.Services
{
    public interface IMarketService
    {
        // W prawidziwej aplikacji bazodanowej obiekt ten odpowiadłby za komunikację z bazą danych

        // Pobieranie listy kategorii z bazy danych
        Task<CategoryDto[]> GetCategoriesAsync();

    }
}

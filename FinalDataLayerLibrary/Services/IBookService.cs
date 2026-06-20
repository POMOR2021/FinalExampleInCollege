using FinalDataLayerLibrary.Models;

namespace FinalDataLayerLibrary.Services
{
    public interface IBookService // Интерфейс для реализации сервиса книг
    {
        Task<IEnumerable<FinalBook>> GetAllBookAsync();
        Task<FinalBook> GetBookByIdAsync(string id);
        Task AddAsync(FinalBook book);
        Task UpdateAsync(string id, FinalBook book);
        Task DeleteAsync(string id);
    }
}

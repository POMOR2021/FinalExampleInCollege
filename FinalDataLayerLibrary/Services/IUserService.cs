using FinalDataLayerLibrary.Models;

namespace FinalDataLayerLibrary.Services
{
    public interface IUserService  // Интерфейс для реализации сервиса пользователей
    {
        Task<IEnumerable<FinalUser>> GetAllUserAsync();
        Task<FinalUser> GetUserByIdAsync(string id);
        Task AddAsync(FinalUser user);
        Task UpdateAsync(string fullName, FinalUser user);
        Task DeleteAsync(string id);
    }
}

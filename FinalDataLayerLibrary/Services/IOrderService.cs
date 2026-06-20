using FinalDataLayerLibrary.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FinalDataLayerLibrary.Services
{
    public interface IOrderService // Интерфейс для реализации сервиса заказов
    {
        Task<IEnumerable<FinalOrder>> GetAllOrderAsync();
        Task<FinalOrder> GetOrderByIdAsync(int id);
        Task AddAsync(FinalOrder order);
        Task UpdateAsync(int id, FinalOrder order);
        Task DeleteAsync(int id);
    }
}

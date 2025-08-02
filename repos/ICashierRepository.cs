using ShaTask.DTOs;
using ShaTask.Models;

namespace ShaTask.repo
{
    public interface ICashierRepository
    {
        Task<List<CashierDto>> GetAllAsync();

        Task<CashierDto?> GetByIdAsync(int id);

        Task AddAsync(CashierDto cashier);
        Task UpdateAsync(CashierDto cashier);
        Task DeleteAsync(int id);
    }
}

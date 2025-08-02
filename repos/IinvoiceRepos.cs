using ShaTask.Models;

namespace ShaTask.repo
{
    public interface IInvoiceRepository
    {
        Task<List<InvoiceHeader>> GetAllAsync();
        Task<InvoiceHeader?> GetByIdAsync(long id);
        Task<InvoiceHeader> AddAsync(InvoiceHeader invoice);
        Task UpdateAsync(InvoiceHeader invoice);
        Task DeleteAsync(long id);
    }
}

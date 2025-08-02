using app.Data;
using Microsoft.EntityFrameworkCore;

using ShaTask.Models;

namespace ShaTask.repo
{
    public class InvoiceRepository : IInvoiceRepository
    {
        private readonly dbcontext _context;

        public InvoiceRepository(dbcontext context)
        {
            _context = context;
        }

        public async Task<List<InvoiceHeader>> GetAllAsync()
        {
            return await _context.Set<InvoiceHeader>()
                .Include(i => i.InvoiceDetails)
                .Include(i => i.Cashier)
                .Include(i => i.Branch)
                    .ThenInclude(b => b.City)
                .ToListAsync();
        }

        public async Task<InvoiceHeader?> GetByIdAsync(long id)
        {
            return await _context.Set<InvoiceHeader>()
                .Include(i => i.InvoiceDetails)
                .Include(i => i.Cashier)
                .Include(i => i.Branch)
                    .ThenInclude(b => b.City)
                .FirstOrDefaultAsync(i => i.ID == id);
        }

        public async Task<InvoiceHeader> AddAsync(InvoiceHeader invoice)
        {
            await _context.Set<InvoiceHeader>().AddAsync(invoice);
            await _context.SaveChangesAsync();
            return invoice;
        }

        public async Task UpdateAsync(InvoiceHeader invoice)
        {
            _context.Set<InvoiceHeader>().Update(invoice);
            await _context.SaveChangesAsync();
        }

        public async Task DeleteAsync(long id)
        {
            var invoice = await _context.Set<InvoiceHeader>()
                .Include(i => i.InvoiceDetails)
                .FirstOrDefaultAsync(i => i.ID == id);

            if (invoice != null)
            {
                _context.Set<InvoiceDetail>().RemoveRange(invoice.InvoiceDetails);
                _context.Set<InvoiceHeader>().Remove(invoice);
                await _context.SaveChangesAsync();
            }
        }
    }
}

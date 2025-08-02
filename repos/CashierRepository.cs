using app.Data;
using Microsoft.EntityFrameworkCore;
using ShaTask.DTOs;
using ShaTask.Models;

namespace ShaTask.repo
{
    public class CashierRepository : ICashierRepository
    {
        private readonly dbcontext _context;

        public CashierRepository(dbcontext context)
        {
            _context = context;
        }

        public async Task AddAsync(CashierDto dto)
        {
            var branch = await _context.Set<Branch>()
                .Include(b => b.City)
                .FirstOrDefaultAsync(b => b.BranchName == dto.BranchName && b.City.CityName == dto.CityName);

            if (branch == null)
                throw new Exception("الفرع أو المدينة غير موجودين");

            var cashier = new Cashier
            {
                CashierName = dto.CashierName,
                BranchID = branch.ID
            };

            await _context.Set<Cashier>().AddAsync(cashier);
            await _context.SaveChangesAsync();
        }

        public async Task DeleteAsync(int id)
        {
            var cashier = await _context.Set<Cashier>().FindAsync(id);

            if (cashier == null)
                throw new Exception("الكاشير غير موجود");

            _context.Set<Cashier>().Remove(cashier);
            await _context.SaveChangesAsync();
        }


        public async Task<List<CashierDto>> GetAllAsync()
        {
            var cashiers = await _context.Set<Cashier>()
                .Include(c => c.Branch)
                .ThenInclude(b => b.City)
                .ToListAsync();

            return cashiers.Select(c => new CashierDto
            {
                ID = c.ID,
                CashierName = c.CashierName,
                BranchName = c.Branch.BranchName,
                CityName = c.Branch.City.CityName
            }).ToList();
        }


        public async Task<CashierDto?> GetByIdAsync(int id)
        {
            var cashier = await _context.Set<Cashier>()
                .Include(c => c.Branch)
                .ThenInclude(b => b.City)
                .FirstOrDefaultAsync(c => c.ID == id);

            if (cashier == null)
                return null;

            return new CashierDto
            {
                ID = cashier.ID,
                CashierName = cashier.CashierName,
                BranchName = cashier.Branch.BranchName,
                CityName = cashier.Branch.City.CityName
            };
        }


        public async Task UpdateAsync(CashierDto dto)
        {
            var cashier = await _context.Set<Cashier>()
                .Include(c => c.Branch)
                .ThenInclude(b => b.City)
                .FirstOrDefaultAsync(c => c.ID == dto.ID);

            if (cashier == null)
                throw new Exception("الكاشير غير موجود");

            var branch = await _context.Set<Branch>()
                .Include(b => b.City)
                .FirstOrDefaultAsync(b => b.BranchName == dto.BranchName && b.City.CityName == dto.CityName);

            if (branch == null)
                throw new Exception("الفرع أو المدينة غير موجودين");

            cashier.CashierName = dto.CashierName;
            cashier.BranchID = branch.ID;

            _context.Set<Cashier>().Update(cashier);
            await _context.SaveChangesAsync();
        }

    }
}

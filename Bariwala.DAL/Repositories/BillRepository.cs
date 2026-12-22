using Bariwala.DAL.EF;
using Bariwala.DAL.Model;
using Microsoft.EntityFrameworkCore;

namespace Bariwala.DAL.Repositories
{
    public class BillRepository : IBillRepository
    {
        private readonly AppDbContext _context;
        public BillRepository(AppDbContext context)
        {
            _context = context;
        }

        public async Task<List<Bill>> GetBills(int userId, string role)
        {
            var query = _context.Bills.Include(b => b.Flat).Include(b => b.Tenant).Include(b => b.Payment).AsQueryable();
            if (role == Roles.Owner)
            {
                query = query.Where(b => b.Flat!.OwnerId == userId);
            }
            else if (role == Roles.Tenant)
            {
                query = query.Where(b => b.TenantId == userId);
            }
            return await query.OrderByDescending(b => b.Id).ToListAsync();
        }

        public async Task<Bill?> GetBill(int id)
        {
            return await _context.Bills.Include(b => b.Flat).Include(b => b.Tenant).Include(b => b.Payment)
                .FirstOrDefaultAsync(b => b.Id == id);
        }

        public async Task<bool> BillExists(int flatId, string month)
        {
            return await _context.Bills.AnyAsync(b => b.FlatId == flatId && b.Month == month);
        }

        public async Task Create(Bill bill)
        {
            await _context.Bills.AddAsync(bill);
            await _context.SaveChangesAsync();
        }

        public async Task Update(Bill bill)
        {
            _context.Bills.Update(bill);
            await _context.SaveChangesAsync();
        }

        public async Task Delete(Bill bill)
        {
            _context.Bills.Remove(bill);
            await _context.SaveChangesAsync();
        }
    }
}

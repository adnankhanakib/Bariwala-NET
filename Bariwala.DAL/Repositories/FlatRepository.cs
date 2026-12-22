using Bariwala.DAL.EF;
using Bariwala.DAL.Model;
using Microsoft.EntityFrameworkCore;

namespace Bariwala.DAL.Repositories
{
    public class FlatRepository : IFlatRepository
    {
        private readonly AppDbContext _context;
        public FlatRepository(AppDbContext context)
        {
            _context = context;
        }

        public async Task<List<Flat>> GetFlats(int userId, string role)
        {
            var query = _context.Flats.Include(f => f.Owner).Include(f => f.Tenant).AsQueryable();
            if (role == Roles.Owner)
            {
                query = query.Where(f => f.OwnerId == userId);
            }
            else if (role == Roles.Tenant)
            {
                query = query.Where(f => f.TenantId == userId);
            }
            return await query.OrderByDescending(f => f.Id).ToListAsync();
        }

        public async Task<Flat?> GetFlat(int id)
        {
            return await _context.Flats.Include(f => f.Owner).Include(f => f.Tenant)
                .FirstOrDefaultAsync(f => f.Id == id);
        }

        public async Task<Flat?> GetFlatByNumber(string flatNo, string address)
        {
            return await _context.Flats.FirstOrDefaultAsync(f => f.FlatNo == flatNo && f.Address == address);
        }

        public async Task<Flat?> GetFlatByTenant(int tenantId)
        {
            return await _context.Flats.FirstOrDefaultAsync(f => f.TenantId == tenantId);
        }

        public async Task<bool> HasRecords(int id)
        {
            // Used before deleting a flat
            return await _context.Bills.AnyAsync(b => b.FlatId == id)
                || await _context.MaintenanceRequests.AnyAsync(m => m.FlatId == id);
        }

        public async Task Create(Flat flat)
        {
            await _context.Flats.AddAsync(flat);
            await _context.SaveChangesAsync();
        }

        public async Task Update(Flat flat)
        {
            _context.Flats.Update(flat);
            await _context.SaveChangesAsync();
        }

        public async Task Delete(Flat flat)
        {
            _context.Flats.Remove(flat);
            await _context.SaveChangesAsync();
        }
    }
}

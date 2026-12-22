using Bariwala.DAL.EF;
using Bariwala.DAL.Model;
using Microsoft.EntityFrameworkCore;

namespace Bariwala.DAL.Repositories
{
    public class MaintenanceRepository : IMaintenanceRepository
    {
        private readonly AppDbContext _context;
        public MaintenanceRepository(AppDbContext context)
        {
            _context = context;
        }

        public async Task<List<MaintenanceRequest>> GetRequests(int userId, string role)
        {
            var query = _context.MaintenanceRequests.Include(m => m.Flat).Include(m => m.Tenant).Include(m => m.Vendor).AsQueryable();
            if (role == Roles.Owner)
            {
                query = query.Where(m => m.Flat!.OwnerId == userId);
            }
            else if (role == Roles.Tenant)
            {
                query = query.Where(m => m.TenantId == userId);
            }
            return await query.OrderByDescending(m => m.Id).ToListAsync();
        }

        public async Task<MaintenanceRequest?> GetRequest(int id)
        {
            return await _context.MaintenanceRequests.Include(m => m.Flat).Include(m => m.Tenant).Include(m => m.Vendor)
                .FirstOrDefaultAsync(m => m.Id == id);
        }

        public async Task Create(MaintenanceRequest request)
        {
            await _context.MaintenanceRequests.AddAsync(request);
            await _context.SaveChangesAsync();
        }

        public async Task Update(MaintenanceRequest request)
        {
            _context.MaintenanceRequests.Update(request);
            await _context.SaveChangesAsync();
        }

        public async Task Delete(MaintenanceRequest request)
        {
            _context.MaintenanceRequests.Remove(request);
            await _context.SaveChangesAsync();
        }
    }
}

using Bariwala.DAL.EF;
using Bariwala.DAL.Model;
using Microsoft.EntityFrameworkCore;

namespace Bariwala.DAL.Repositories
{
    public class VendorRepository : IVendorRepository
    {
        private readonly AppDbContext _context;
        public VendorRepository(AppDbContext context)
        {
            _context = context;
        }

        public async Task<List<Vendor>> GetVendors()
        {
            return await _context.Vendors.ToListAsync();
        }

        public async Task<Vendor?> GetVendor(int id)
        {
            return await _context.Vendors.FirstOrDefaultAsync(v => v.Id == id);
        }

        public async Task<bool> IsUsed(int id)
        {
            return await _context.MaintenanceRequests.AnyAsync(m => m.VendorId == id);
        }

        public async Task Create(Vendor vendor)
        {
            await _context.Vendors.AddAsync(vendor);
            await _context.SaveChangesAsync();
        }

        public async Task Update(Vendor vendor)
        {
            _context.Vendors.Update(vendor);
            await _context.SaveChangesAsync();
        }

        public async Task Delete(Vendor vendor)
        {
            _context.Vendors.Remove(vendor);
            await _context.SaveChangesAsync();
        }
    }
}

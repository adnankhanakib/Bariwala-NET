using Bariwala.DAL.EF;
using Bariwala.DAL.Model;
using Microsoft.EntityFrameworkCore;

namespace Bariwala.DAL.Repositories
{
    public class UserRepository : IUserRepository
    {
        private readonly AppDbContext _context;
        public UserRepository(AppDbContext context)
        {
            _context = context;
        }

        public async Task<List<User>> GetUsers()
        {
            return await _context.Users.ToListAsync();
        }

        public async Task<User?> GetUser(int id)
        {
            return await _context.Users.FirstOrDefaultAsync(u => u.Id == id);
        }

        public async Task<User?> GetUserByEmail(string email)
        {
            return await _context.Users.FirstOrDefaultAsync(u => u.Email == email);
        }

        public async Task<bool> HasRecords(int id)
        {
            // Used before deleting a user
            return await _context.Flats.AnyAsync(f => f.OwnerId == id || f.TenantId == id)
                || await _context.Bills.AnyAsync(b => b.TenantId == id)
                || await _context.MaintenanceRequests.AnyAsync(m => m.TenantId == id)
                || await _context.FamilyMembers.AnyAsync(m => m.TenantId == id);
        }

        public async Task Create(User user)
        {
            await _context.Users.AddAsync(user);
            await _context.SaveChangesAsync();
        }

        public async Task Update(User user)
        {
            _context.Users.Update(user);
            await _context.SaveChangesAsync();
        }

        public async Task Delete(User user)
        {
            _context.Users.Remove(user);
            await _context.SaveChangesAsync();
        }
    }
}

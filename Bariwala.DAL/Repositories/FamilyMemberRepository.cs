using Bariwala.DAL.EF;
using Bariwala.DAL.Model;
using Microsoft.EntityFrameworkCore;

namespace Bariwala.DAL.Repositories
{
    public class FamilyMemberRepository : IFamilyMemberRepository
    {
        private readonly AppDbContext _context;
        public FamilyMemberRepository(AppDbContext context)
        {
            _context = context;
        }

        public async Task<List<FamilyMember>> GetMembers(int tenantId)
        {
            return await _context.FamilyMembers.Where(m => m.TenantId == tenantId).ToListAsync();
        }

        public async Task<FamilyMember?> GetMember(int id)
        {
            return await _context.FamilyMembers.FirstOrDefaultAsync(m => m.Id == id);
        }

        public async Task Create(FamilyMember member)
        {
            await _context.FamilyMembers.AddAsync(member);
            await _context.SaveChangesAsync();
        }

        public async Task Update(FamilyMember member)
        {
            _context.FamilyMembers.Update(member);
            await _context.SaveChangesAsync();
        }

        public async Task Delete(FamilyMember member)
        {
            _context.FamilyMembers.Remove(member);
            await _context.SaveChangesAsync();
        }
    }
}

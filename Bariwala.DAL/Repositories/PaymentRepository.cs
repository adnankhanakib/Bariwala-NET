using Bariwala.DAL.EF;
using Bariwala.DAL.Model;
using Microsoft.EntityFrameworkCore;

namespace Bariwala.DAL.Repositories
{
    public class PaymentRepository : IPaymentRepository
    {
        private readonly AppDbContext _context;
        public PaymentRepository(AppDbContext context)
        {
            _context = context;
        }

        public async Task<List<Payment>> GetPayments(int userId, string role)
        {
            var query = _context.Payments.Include(p => p.Bill).ThenInclude(b => b!.Flat).AsQueryable();
            if (role == Roles.Owner)
            {
                query = query.Where(p => p.Bill!.Flat!.OwnerId == userId);
            }
            else if (role == Roles.Tenant)
            {
                query = query.Where(p => p.Bill!.TenantId == userId);
            }
            return await query.OrderByDescending(p => p.Id).ToListAsync();
        }

        public async Task<Payment?> GetPayment(int id)
        {
            return await _context.Payments.Include(p => p.Bill).ThenInclude(b => b!.Flat)
                .FirstOrDefaultAsync(p => p.Id == id);
        }

        public async Task Create(Payment payment)
        {
            await _context.Payments.AddAsync(payment);
            await _context.SaveChangesAsync();
        }
    }
}

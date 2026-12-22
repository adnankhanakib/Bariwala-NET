using Bariwala.DAL.Model;

namespace Bariwala.DAL.Repositories
{
    public interface IPaymentRepository
    {
        Task<List<Payment>> GetPayments(int userId, string role);
        Task<Payment?> GetPayment(int id);
        Task Create(Payment payment);
    }
}

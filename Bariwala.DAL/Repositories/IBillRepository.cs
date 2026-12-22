using Bariwala.DAL.Model;

namespace Bariwala.DAL.Repositories
{
    public interface IBillRepository
    {
        Task<List<Bill>> GetBills(int userId, string role);
        Task<Bill?> GetBill(int id);
        Task<bool> BillExists(int flatId, string month);
        Task Create(Bill bill);
        Task Update(Bill bill);
        Task Delete(Bill bill);
    }
}

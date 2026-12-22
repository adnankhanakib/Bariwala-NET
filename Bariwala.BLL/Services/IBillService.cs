using Bariwala.BLL.DTOs;

namespace Bariwala.BLL.Services
{
    public interface IBillService
    {
        Task<List<BillDto>> GetBills(int userId, string role);
        Task<BillDto> GetBill(int id, int userId, string role);
        Task<BillDto> CreateBill(CreateBillDto dto, int ownerId);
        Task<BillDto> UpdateBill(int id, UpdateBillDto dto, int ownerId);
        Task DeleteBill(int id, int ownerId);
    }
}

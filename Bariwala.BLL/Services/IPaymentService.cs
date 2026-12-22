using Bariwala.BLL.DTOs;

namespace Bariwala.BLL.Services
{
    public interface IPaymentService
    {
        Task<List<PaymentDto>> GetPayments(int userId, string role);
        Task<PaymentDto> GetPayment(int id, int userId, string role);
        Task<PaymentDto> PayBill(CreatePaymentDto dto, int tenantId);
    }
}

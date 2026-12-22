using AutoMapper;
using Bariwala.BLL.DTOs;
using Bariwala.DAL.Model;
using Bariwala.DAL.Repositories;

namespace Bariwala.BLL.Services
{
    public class PaymentService : IPaymentService
    {
        private readonly IPaymentRepository _repo;
        private readonly IBillRepository _billRepo;
        private readonly IMapper _mapper;
        public PaymentService(IPaymentRepository repo, IBillRepository billRepo, IMapper mapper)
        {
            _repo = repo;
            _billRepo = billRepo;
            _mapper = mapper;
        }

        public async Task<List<PaymentDto>> GetPayments(int userId, string role)
        {
            return _mapper.Map<List<PaymentDto>>(await _repo.GetPayments(userId, role));
        }

        public async Task<PaymentDto> GetPayment(int id, int userId, string role)
        {
            var payment = await _repo.GetPayment(id);
            var allowed = payment != null &&
                (role == Roles.Admin ||
                (role == Roles.Owner && payment.Bill!.Flat!.OwnerId == userId) ||
                (role == Roles.Tenant && payment.Bill!.TenantId == userId));
            if (!allowed)
            {
                throw new AppException(404, "Payment not found");
            }
            return _mapper.Map<PaymentDto>(payment);
        }

        public async Task<PaymentDto> PayBill(CreatePaymentDto dto, int tenantId)
        {
            var bill = await _billRepo.GetBill(dto.BillId);
            if (bill == null || bill.TenantId != tenantId)
            {
                throw new AppException(404, "Bill not found");
            }
            if (bill.Payment != null)
            {
                throw new AppException(409, "This bill is already paid");
            }

            var payment = new Payment
            {
                BillId = bill.Id,
                Amount = bill.Total,
                Method = dto.Method
            };
            await _repo.Create(payment);
            return await GetPayment(payment.Id, tenantId, Roles.Tenant);
        }
    }
}

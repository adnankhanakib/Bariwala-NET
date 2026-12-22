using AutoMapper;
using Bariwala.BLL.DTOs;
using Bariwala.DAL.Model;
using Bariwala.DAL.Repositories;

namespace Bariwala.BLL.Services
{
    public class BillService : IBillService
    {
        private readonly IBillRepository _repo;
        private readonly IFlatRepository _flatRepo;
        private readonly IMapper _mapper;
        public BillService(IBillRepository repo, IFlatRepository flatRepo, IMapper mapper)
        {
            _repo = repo;
            _flatRepo = flatRepo;
            _mapper = mapper;
        }

        public async Task<List<BillDto>> GetBills(int userId, string role)
        {
            return _mapper.Map<List<BillDto>>(await _repo.GetBills(userId, role));
        }

        public async Task<BillDto> GetBill(int id, int userId, string role)
        {
            return _mapper.Map<BillDto>(await FindBill(id, userId, role));
        }

        public async Task<BillDto> CreateBill(CreateBillDto dto, int ownerId)
        {
            var flat = await _flatRepo.GetFlat(dto.FlatId);
            if (flat == null || flat.OwnerId != ownerId)
            {
                throw new AppException(404, "Flat not found");
            }
            if (flat.TenantId == null)
            {
                throw new AppException(409, "This flat has no tenant to bill");
            }
            if (await _repo.BillExists(flat.Id, dto.Month))
            {
                throw new AppException(409, "This flat already has a bill for this month");
            }

            var bill = _mapper.Map<Bill>(dto);
            bill.Rent = flat.Rent;
            bill.TenantId = flat.TenantId.Value;
            await _repo.Create(bill);
            return await GetBill(bill.Id, ownerId, Roles.Owner);
        }

        public async Task<BillDto> UpdateBill(int id, UpdateBillDto dto, int ownerId)
        {
            var bill = await FindBill(id, ownerId, Roles.Owner);
            CheckNotPaid(bill);
            _mapper.Map(dto, bill);
            await _repo.Update(bill);
            return _mapper.Map<BillDto>(bill);
        }

        public async Task DeleteBill(int id, int ownerId)
        {
            var bill = await FindBill(id, ownerId, Roles.Owner);
            CheckNotPaid(bill);
            await _repo.Delete(bill);
        }

        private static void CheckNotPaid(Bill bill)
        {
            if (bill.Payment != null)
            {
                throw new AppException(409, "A paid bill cannot be changed or deleted");
            }
        }

        // Returns the bill only if this user is allowed to see it
        private async Task<Bill> FindBill(int id, int userId, string role)
        {
            var bill = await _repo.GetBill(id);
            var allowed = bill != null &&
                (role == Roles.Admin ||
                (role == Roles.Owner && bill.Flat!.OwnerId == userId) ||
                (role == Roles.Tenant && bill.TenantId == userId));
            if (!allowed)
            {
                throw new AppException(404, "Bill not found");
            }
            return bill!;
        }
    }
}

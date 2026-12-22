using AutoMapper;
using Bariwala.BLL.DTOs;
using Bariwala.DAL.Model;
using Bariwala.DAL.Repositories;

namespace Bariwala.BLL.Services
{
    public class MaintenanceService : IMaintenanceService
    {
        private readonly IMaintenanceRepository _repo;
        private readonly IFlatRepository _flatRepo;
        private readonly IVendorRepository _vendorRepo;
        private readonly IMapper _mapper;
        public MaintenanceService(IMaintenanceRepository repo, IFlatRepository flatRepo, IVendorRepository vendorRepo, IMapper mapper)
        {
            _repo = repo;
            _flatRepo = flatRepo;
            _vendorRepo = vendorRepo;
            _mapper = mapper;
        }

        public async Task<List<MaintenanceDto>> GetRequests(int userId, string role)
        {
            return _mapper.Map<List<MaintenanceDto>>(await _repo.GetRequests(userId, role));
        }

        public async Task<MaintenanceDto> GetRequest(int id, int userId, string role)
        {
            return _mapper.Map<MaintenanceDto>(await FindRequest(id, userId, role));
        }

        public async Task<MaintenanceDto> CreateRequest(SaveMaintenanceDto dto, int tenantId)
        {
            var flat = await _flatRepo.GetFlatByTenant(tenantId);
            if (flat == null)
            {
                throw new AppException(409, "You are not renting any flat");
            }
            var request = _mapper.Map<MaintenanceRequest>(dto);
            request.FlatId = flat.Id;
            request.TenantId = tenantId;
            await _repo.Create(request);
            return await GetRequest(request.Id, tenantId, Roles.Tenant);
        }

        public async Task<MaintenanceDto> UpdateRequest(int id, SaveMaintenanceDto dto, int tenantId)
        {
            var request = await FindRequest(id, tenantId, Roles.Tenant);
            CheckPending(request);
            _mapper.Map(dto, request);
            await _repo.Update(request);
            return _mapper.Map<MaintenanceDto>(request);
        }

        public async Task DeleteRequest(int id, int tenantId)
        {
            var request = await FindRequest(id, tenantId, Roles.Tenant);
            CheckPending(request);
            await _repo.Delete(request);
        }

        public async Task<MaintenanceDto> ChangeStatus(int id, ChangeStatusDto dto, int ownerId)
        {
            var request = await FindRequest(id, ownerId, Roles.Owner);
            if (request.Status == RequestStatus.Completed || request.Status == RequestStatus.Rejected)
            {
                throw new AppException(409, "This request is already closed");
            }
            if (dto.VendorId != null)
            {
                var vendor = await _vendorRepo.GetVendor(dto.VendorId.Value);
                if (vendor == null)
                {
                    throw new AppException(404, "Vendor not found");
                }
                request.VendorId = vendor.Id;
                request.Vendor = vendor;
            }
            request.Status = dto.Status;
            await _repo.Update(request);
            return _mapper.Map<MaintenanceDto>(request);
        }

        // The tenant can change a request only before the owner starts on it
        private static void CheckPending(MaintenanceRequest request)
        {
            if (request.Status != RequestStatus.Pending)
            {
                throw new AppException(409, "Only a pending request can be changed or deleted");
            }
        }

        // Returns the request only if this user is allowed to see it
        private async Task<MaintenanceRequest> FindRequest(int id, int userId, string role)
        {
            var request = await _repo.GetRequest(id);
            var allowed = request != null &&
                (role == Roles.Admin ||
                (role == Roles.Owner && request.Flat!.OwnerId == userId) ||
                (role == Roles.Tenant && request.TenantId == userId));
            if (!allowed)
            {
                throw new AppException(404, "Maintenance request not found");
            }
            return request!;
        }
    }
}

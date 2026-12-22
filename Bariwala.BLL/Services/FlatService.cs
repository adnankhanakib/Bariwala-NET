using AutoMapper;
using Bariwala.BLL.DTOs;
using Bariwala.DAL.Model;
using Bariwala.DAL.Repositories;

namespace Bariwala.BLL.Services
{
    public class FlatService : IFlatService
    {
        private readonly IFlatRepository _repo;
        private readonly IUserRepository _userRepo;
        private readonly IMapper _mapper;
        public FlatService(IFlatRepository repo, IUserRepository userRepo, IMapper mapper)
        {
            _repo = repo;
            _userRepo = userRepo;
            _mapper = mapper;
        }

        public async Task<List<FlatDto>> GetFlats(int userId, string role)
        {
            return _mapper.Map<List<FlatDto>>(await _repo.GetFlats(userId, role));
        }

        public async Task<FlatDto> GetFlat(int id, int userId, string role)
        {
            return _mapper.Map<FlatDto>(await FindFlat(id, userId, role));
        }

        public async Task<FlatDto> CreateFlat(SaveFlatDto dto, int ownerId)
        {
            await CheckDuplicate(dto, 0);
            var flat = _mapper.Map<Flat>(dto);
            flat.OwnerId = ownerId;
            await _repo.Create(flat);
            return await GetFlat(flat.Id, ownerId, Roles.Owner);
        }

        public async Task<FlatDto> UpdateFlat(int id, SaveFlatDto dto, int ownerId)
        {
            var flat = await FindFlat(id, ownerId, Roles.Owner);
            await CheckDuplicate(dto, id);
            _mapper.Map(dto, flat);
            await _repo.Update(flat);
            return _mapper.Map<FlatDto>(flat);
        }

        public async Task DeleteFlat(int id, int ownerId)
        {
            var flat = await FindFlat(id, ownerId, Roles.Owner);
            if (flat.TenantId != null)
            {
                throw new AppException(409, "Remove the tenant before deleting the flat");
            }
            if (await _repo.HasRecords(id))
            {
                throw new AppException(409, "This flat has bills or maintenance requests and cannot be deleted");
            }
            await _repo.Delete(flat);
        }

        public async Task<FlatDto> AssignTenant(int id, AssignTenantDto dto, int ownerId)
        {
            var flat = await FindFlat(id, ownerId, Roles.Owner);
            if (flat.TenantId != null)
            {
                throw new AppException(409, "This flat already has a tenant");
            }

            var tenant = await _userRepo.GetUserByEmail(dto.TenantEmail.ToLower());
            if (tenant == null || tenant.Role != Roles.Tenant)
            {
                throw new AppException(404, "No tenant found with this email");
            }
            if (await _repo.GetFlatByTenant(tenant.Id) != null)
            {
                throw new AppException(409, "This tenant already rents a flat");
            }

            flat.TenantId = tenant.Id;
            flat.Tenant = tenant;
            await _repo.Update(flat);
            return _mapper.Map<FlatDto>(flat);
        }

        public async Task<FlatDto> RemoveTenant(int id, int ownerId)
        {
            var flat = await FindFlat(id, ownerId, Roles.Owner);
            if (flat.TenantId == null)
            {
                throw new AppException(409, "This flat has no tenant");
            }
            flat.TenantId = null;
            flat.Tenant = null;
            await _repo.Update(flat);
            return _mapper.Map<FlatDto>(flat);
        }

        // Returns the flat only if this user is allowed to see it
        private async Task<Flat> FindFlat(int id, int userId, string role)
        {
            var flat = await _repo.GetFlat(id);
            var allowed = flat != null &&
                (role == Roles.Admin ||
                (role == Roles.Owner && flat.OwnerId == userId) ||
                (role == Roles.Tenant && flat.TenantId == userId));
            if (!allowed)
            {
                throw new AppException(404, "Flat not found");
            }
            return flat!;
        }

        private async Task CheckDuplicate(SaveFlatDto dto, int id)
        {
            var same = await _repo.GetFlatByNumber(dto.FlatNo, dto.Address);
            if (same != null && same.Id != id)
            {
                throw new AppException(409, "This flat number already exists at this address");
            }
        }
    }
}

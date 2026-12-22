using AutoMapper;
using Bariwala.BLL.DTOs;
using Bariwala.DAL.Model;
using Bariwala.DAL.Repositories;

namespace Bariwala.BLL.Services
{
    public class VendorService : IVendorService
    {
        private readonly IVendorRepository _repo;
        private readonly IMapper _mapper;
        public VendorService(IVendorRepository repo, IMapper mapper)
        {
            _repo = repo;
            _mapper = mapper;
        }

        public async Task<List<VendorDto>> GetVendors()
        {
            return _mapper.Map<List<VendorDto>>(await _repo.GetVendors());
        }

        public async Task<VendorDto> GetVendor(int id)
        {
            return _mapper.Map<VendorDto>(await FindVendor(id));
        }

        public async Task<VendorDto> CreateVendor(SaveVendorDto dto)
        {
            var vendor = _mapper.Map<Vendor>(dto);
            await _repo.Create(vendor);
            return _mapper.Map<VendorDto>(vendor);
        }

        public async Task<VendorDto> UpdateVendor(int id, SaveVendorDto dto)
        {
            var vendor = await FindVendor(id);
            _mapper.Map(dto, vendor);
            await _repo.Update(vendor);
            return _mapper.Map<VendorDto>(vendor);
        }

        public async Task DeleteVendor(int id)
        {
            var vendor = await FindVendor(id);
            if (await _repo.IsUsed(id))
            {
                throw new AppException(409, "This vendor is used in a maintenance request and cannot be deleted");
            }
            await _repo.Delete(vendor);
        }

        private async Task<Vendor> FindVendor(int id)
        {
            return await _repo.GetVendor(id) ?? throw new AppException(404, "Vendor not found");
        }
    }
}

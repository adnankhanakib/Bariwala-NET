using Bariwala.BLL.DTOs;

namespace Bariwala.BLL.Services
{
    public interface IVendorService
    {
        Task<List<VendorDto>> GetVendors();
        Task<VendorDto> GetVendor(int id);
        Task<VendorDto> CreateVendor(SaveVendorDto dto);
        Task<VendorDto> UpdateVendor(int id, SaveVendorDto dto);
        Task DeleteVendor(int id);
    }
}

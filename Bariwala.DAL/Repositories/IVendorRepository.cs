using Bariwala.DAL.Model;

namespace Bariwala.DAL.Repositories
{
    public interface IVendorRepository
    {
        Task<List<Vendor>> GetVendors();
        Task<Vendor?> GetVendor(int id);
        Task<bool> IsUsed(int id);
        Task Create(Vendor vendor);
        Task Update(Vendor vendor);
        Task Delete(Vendor vendor);
    }
}

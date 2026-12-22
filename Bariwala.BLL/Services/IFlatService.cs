using Bariwala.BLL.DTOs;

namespace Bariwala.BLL.Services
{
    public interface IFlatService
    {
        Task<List<FlatDto>> GetFlats(int userId, string role);
        Task<FlatDto> GetFlat(int id, int userId, string role);
        Task<FlatDto> CreateFlat(SaveFlatDto dto, int ownerId);
        Task<FlatDto> UpdateFlat(int id, SaveFlatDto dto, int ownerId);
        Task DeleteFlat(int id, int ownerId);
        Task<FlatDto> AssignTenant(int id, AssignTenantDto dto, int ownerId);
        Task<FlatDto> RemoveTenant(int id, int ownerId);
    }
}

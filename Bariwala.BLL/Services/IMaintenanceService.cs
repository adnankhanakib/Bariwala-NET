using Bariwala.BLL.DTOs;

namespace Bariwala.BLL.Services
{
    public interface IMaintenanceService
    {
        Task<List<MaintenanceDto>> GetRequests(int userId, string role);
        Task<MaintenanceDto> GetRequest(int id, int userId, string role);
        Task<MaintenanceDto> CreateRequest(SaveMaintenanceDto dto, int tenantId);
        Task<MaintenanceDto> UpdateRequest(int id, SaveMaintenanceDto dto, int tenantId);
        Task DeleteRequest(int id, int tenantId);
        Task<MaintenanceDto> ChangeStatus(int id, ChangeStatusDto dto, int ownerId);
    }
}

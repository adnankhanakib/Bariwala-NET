using Bariwala.DAL.Model;

namespace Bariwala.DAL.Repositories
{
    public interface IMaintenanceRepository
    {
        Task<List<MaintenanceRequest>> GetRequests(int userId, string role);
        Task<MaintenanceRequest?> GetRequest(int id);
        Task Create(MaintenanceRequest request);
        Task Update(MaintenanceRequest request);
        Task Delete(MaintenanceRequest request);
    }
}

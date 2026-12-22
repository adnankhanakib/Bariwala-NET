using Bariwala.DAL.Model;

namespace Bariwala.DAL.Repositories
{
    public interface IFlatRepository
    {
        Task<List<Flat>> GetFlats(int userId, string role);
        Task<Flat?> GetFlat(int id);
        Task<Flat?> GetFlatByNumber(string flatNo, string address);
        Task<Flat?> GetFlatByTenant(int tenantId);
        Task<bool> HasRecords(int id);
        Task Create(Flat flat);
        Task Update(Flat flat);
        Task Delete(Flat flat);
    }
}

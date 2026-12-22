using Bariwala.DAL.Model;

namespace Bariwala.DAL.Repositories
{
    public interface IUserRepository
    {
        Task<List<User>> GetUsers();
        Task<User?> GetUser(int id);
        Task<User?> GetUserByEmail(string email);
        Task<bool> HasRecords(int id);
        Task Create(User user);
        Task Update(User user);
        Task Delete(User user);
    }
}

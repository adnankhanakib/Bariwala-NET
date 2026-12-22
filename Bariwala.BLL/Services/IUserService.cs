using Bariwala.BLL.DTOs;

namespace Bariwala.BLL.Services
{
    public interface IUserService
    {
        Task<UserDto> Register(RegisterDto dto);
        Task<UserDto> Login(LoginDto dto);
        Task<List<UserDto>> GetUsers();
        Task<UserDto> GetUser(int id);
        Task<UserDto> CreateUser(CreateUserDto dto);
        Task<UserDto> UpdateUser(int id, UpdateUserDto dto);
        Task DeleteUser(int id, int adminId);
    }
}

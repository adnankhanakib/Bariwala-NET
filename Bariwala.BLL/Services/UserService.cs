using AutoMapper;
using Bariwala.BLL.DTOs;
using Bariwala.DAL.Model;
using Bariwala.DAL.Repositories;

namespace Bariwala.BLL.Services
{
    public class UserService : IUserService
    {
        private readonly IUserRepository _repo;
        private readonly IMapper _mapper;
        public UserService(IUserRepository repo, IMapper mapper)
        {
            _repo = repo;
            _mapper = mapper;
        }

        public async Task<UserDto> Register(RegisterDto dto)
        {
            return await SaveNewUser(_mapper.Map<User>(dto));
        }

        public async Task<UserDto> CreateUser(CreateUserDto dto)
        {
            return await SaveNewUser(_mapper.Map<User>(dto));
        }

        public async Task<UserDto> Login(LoginDto dto)
        {
            var user = await _repo.GetUserByEmail(dto.Email.ToLower());
            if (user == null || !PasswordHelper.Verify(dto.Password, user.Password))
            {
                throw new AppException(401, "Invalid email or password");
            }
            return _mapper.Map<UserDto>(user);
        }

        public async Task<List<UserDto>> GetUsers()
        {
            return _mapper.Map<List<UserDto>>(await _repo.GetUsers());
        }

        public async Task<UserDto> GetUser(int id)
        {
            return _mapper.Map<UserDto>(await FindUser(id));
        }

        public async Task<UserDto> UpdateUser(int id, UpdateUserDto dto)
        {
            var user = await FindUser(id);
            user.Name = dto.Name;
            user.Phone = dto.Phone;
            await _repo.Update(user);
            return _mapper.Map<UserDto>(user);
        }

        public async Task DeleteUser(int id, int adminId)
        {
            var user = await FindUser(id);
            if (id == adminId)
            {
                throw new AppException(409, "You cannot delete your own account");
            }
            if (await _repo.HasRecords(id))
            {
                throw new AppException(409, "This user has flats, bills or other records and cannot be deleted");
            }
            await _repo.Delete(user);
        }

        private async Task<UserDto> SaveNewUser(User user)
        {
            user.Email = user.Email.ToLower();
            if (await _repo.GetUserByEmail(user.Email) != null)
            {
                throw new AppException(409, "User with this email already exists");
            }
            user.Password = PasswordHelper.Hash(user.Password);
            await _repo.Create(user);
            return _mapper.Map<UserDto>(user);
        }

        private async Task<User> FindUser(int id)
        {
            return await _repo.GetUser(id) ?? throw new AppException(404, "User not found");
        }
    }
}

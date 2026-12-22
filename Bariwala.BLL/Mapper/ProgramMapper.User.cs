using Bariwala.BLL.DTOs;
using Bariwala.DAL.Model;

namespace Bariwala.BLL.Mapper
{
    public partial class ProgramMapper
    {
        partial void UserMaps()
        {
            // Model -> DTO (the password is not in UserDto, so it is never sent)
            CreateMap<User, UserDto>();

            // DTO -> Model
            CreateMap<RegisterDto, User>();
            CreateMap<CreateUserDto, User>();
        }
    }
}

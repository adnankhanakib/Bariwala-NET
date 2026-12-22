using Bariwala.BLL.DTOs;
using Bariwala.DAL.Model;

namespace Bariwala.BLL.Mapper
{
    public partial class ProgramMapper
    {
        partial void PaymentMaps()
        {
            // Model -> DTO
            CreateMap<Payment, PaymentDto>()
                .ForMember(d => d.FlatNo, o => o.MapFrom(s => s.Bill!.Flat!.FlatNo))
                .ForMember(d => d.Month, o => o.MapFrom(s => s.Bill!.Month));
            CreateMap<FamilyMember, FamilyMemberDto>();

            // DTO -> Model
            CreateMap<SaveFamilyMemberDto, FamilyMember>();
        }
    }
}

using Bariwala.BLL.DTOs;
using Bariwala.DAL.Model;

namespace Bariwala.BLL.Mapper
{
    public partial class ProgramMapper
    {
        partial void FlatMaps()
        {
            // Model -> DTO. AutoMapper fills OwnerName from Owner.Name and TenantName from Tenant.Name
            CreateMap<Flat, FlatDto>();
            CreateMap<Bill, BillDto>()
                .ForMember(d => d.FlatNo, o => o.MapFrom(s => s.Flat!.FlatNo))
                .ForMember(d => d.IsPaid, o => o.MapFrom(s => s.Payment != null));

            // DTO -> Model
            CreateMap<SaveFlatDto, Flat>();
            CreateMap<CreateBillDto, Bill>();
            CreateMap<UpdateBillDto, Bill>();
        }
    }
}

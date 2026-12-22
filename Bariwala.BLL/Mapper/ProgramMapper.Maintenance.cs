using Bariwala.BLL.DTOs;
using Bariwala.DAL.Model;

namespace Bariwala.BLL.Mapper
{
    public partial class ProgramMapper
    {
        partial void MaintenanceMaps()
        {
            // Model -> DTO
            CreateMap<MaintenanceRequest, MaintenanceDto>()
                .ForMember(d => d.FlatNo, o => o.MapFrom(s => s.Flat!.FlatNo));
            CreateMap<Vendor, VendorDto>();

            // DTO -> Model
            CreateMap<SaveMaintenanceDto, MaintenanceRequest>();
            CreateMap<SaveVendorDto, Vendor>();
        }
    }
}

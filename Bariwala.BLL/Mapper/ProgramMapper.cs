using AutoMapper;

namespace Bariwala.BLL.Mapper
{
    // "partial" lets each model pair keep its maps in its own file
    // (ProgramMapper.User.cs, ProgramMapper.Flat.cs ...), so teammates never edit the same file
    public partial class ProgramMapper : Profile
    {
        public ProgramMapper()
        {
            UserMaps();
            FlatMaps();
            PaymentMaps();
            MaintenanceMaps();
        }

        // Each pair fills one of these in its own file. A missing one is simply skipped.
        partial void UserMaps();
        partial void FlatMaps();
        partial void PaymentMaps();
        partial void MaintenanceMaps();
    }
}

using Bariwala.BLL.DTOs;

namespace Bariwala.BLL.Services
{
    public interface IFamilyMemberService
    {
        Task<List<FamilyMemberDto>> GetMembers(int tenantId);
        Task<FamilyMemberDto> GetMember(int id, int tenantId);
        Task<FamilyMemberDto> CreateMember(SaveFamilyMemberDto dto, int tenantId);
        Task<FamilyMemberDto> UpdateMember(int id, SaveFamilyMemberDto dto, int tenantId);
        Task DeleteMember(int id, int tenantId);
    }
}

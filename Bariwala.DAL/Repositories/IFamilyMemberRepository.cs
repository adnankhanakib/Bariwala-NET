using Bariwala.DAL.Model;

namespace Bariwala.DAL.Repositories
{
    public interface IFamilyMemberRepository
    {
        Task<List<FamilyMember>> GetMembers(int tenantId);
        Task<FamilyMember?> GetMember(int id);
        Task Create(FamilyMember member);
        Task Update(FamilyMember member);
        Task Delete(FamilyMember member);
    }
}

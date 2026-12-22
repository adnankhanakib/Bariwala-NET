using AutoMapper;
using Bariwala.BLL.DTOs;
using Bariwala.DAL.Model;
using Bariwala.DAL.Repositories;

namespace Bariwala.BLL.Services
{
    public class FamilyMemberService : IFamilyMemberService
    {
        private readonly IFamilyMemberRepository _repo;
        private readonly IMapper _mapper;
        public FamilyMemberService(IFamilyMemberRepository repo, IMapper mapper)
        {
            _repo = repo;
            _mapper = mapper;
        }

        public async Task<List<FamilyMemberDto>> GetMembers(int tenantId)
        {
            return _mapper.Map<List<FamilyMemberDto>>(await _repo.GetMembers(tenantId));
        }

        public async Task<FamilyMemberDto> GetMember(int id, int tenantId)
        {
            return _mapper.Map<FamilyMemberDto>(await FindMember(id, tenantId));
        }

        public async Task<FamilyMemberDto> CreateMember(SaveFamilyMemberDto dto, int tenantId)
        {
            var member = _mapper.Map<FamilyMember>(dto);
            member.TenantId = tenantId;
            await _repo.Create(member);
            return _mapper.Map<FamilyMemberDto>(member);
        }

        public async Task<FamilyMemberDto> UpdateMember(int id, SaveFamilyMemberDto dto, int tenantId)
        {
            var member = await FindMember(id, tenantId);
            _mapper.Map(dto, member);
            await _repo.Update(member);
            return _mapper.Map<FamilyMemberDto>(member);
        }

        public async Task DeleteMember(int id, int tenantId)
        {
            var member = await FindMember(id, tenantId);
            await _repo.Delete(member);
        }

        private async Task<FamilyMember> FindMember(int id, int tenantId)
        {
            var member = await _repo.GetMember(id);
            if (member == null || member.TenantId != tenantId)
            {
                throw new AppException(404, "Family member not found");
            }
            return member;
        }
    }
}

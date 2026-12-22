using Bariwala.BLL.DTOs;
using Bariwala.BLL.Services;
using Bariwala.DAL.Model;
using Bariwala.Guard;
using Microsoft.AspNetCore.Mvc;

namespace Bariwala.Controllers
{
    [SessionAuthorizer(Roles.Tenant)]
    public class FamilyMemberController : BaseController
    {
        private readonly IFamilyMemberService _familyService;
        public FamilyMemberController(IFamilyMemberService familyService)
        {
            _familyService = familyService;
        }

        [HttpGet]
        public async Task<IActionResult> GetMembers()
        {
            return Ok(await _familyService.GetMembers(UserId));
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetMember(int id)
        {
            return Ok(await _familyService.GetMember(id, UserId));
        }

        [HttpPost]
        public async Task<IActionResult> CreateMember(SaveFamilyMemberDto dto)
        {
            var member = await _familyService.CreateMember(dto, UserId);
            return CreatedAtAction(nameof(GetMember), new { id = member.Id }, member);
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> UpdateMember(int id, SaveFamilyMemberDto dto)
        {
            return Ok(await _familyService.UpdateMember(id, dto, UserId));
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteMember(int id)
        {
            await _familyService.DeleteMember(id, UserId);
            return NoContent();
        }
    }
}

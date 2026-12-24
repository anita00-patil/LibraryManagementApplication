using LibraryManagementApplication.DTOs.Members;
using LibraryManagementApplication.Services.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace LibraryManagementApplication.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class MembersController : ControllerBase
    {
        private readonly IMemberService _memberService;

        public MembersController(IMemberService memberService)
        {
            _memberService = memberService;
        }

        // GET: api/members
        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            var members = await _memberService.GetAllAsync();
            return Ok(members);
        }

        // GET: api/members/5
        [HttpGet("{id:int}")]
        public async Task<IActionResult> GetById(int id)
        {
            var member = await _memberService.GetByIdAsync(id);

            if (member == null)
                return NotFound(new { message = "Member not found." });

            return Ok(member);
        }

        // POST: api/members
        [HttpPost]
        public async Task<IActionResult> Create(CreateMemberDto dto)
        {
            var member = await _memberService.CreateAsync(dto);

            return CreatedAtAction(
                nameof(GetById),
                new { id = member.Id },
                member);
        }

        // PUT: api/members/5
        [HttpPut("{id:int}")]
        public async Task<IActionResult> Update(int id, UpdateMemberDto dto)
        {
            var member = await _memberService.UpdateAsync(id, dto);

            if (member == null)
                return NotFound(new { message = "Member not found." });

            return Ok(member);
        }

        // DELETE: api/members/5
        [HttpDelete("{id:int}")]
        public async Task<IActionResult> Delete(int id)
        {
            var deleted = await _memberService.DeleteAsync(id);

            if (!deleted)
                return NotFound(new { message = "Member not found." });

            return NoContent();
        }
    }
}

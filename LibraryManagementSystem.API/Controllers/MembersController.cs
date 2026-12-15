using LibraryManagementSystem.API.DTOs.Members;
using LibraryManagementSystem.API.Interfaces;
using LibraryManagementSystem.API.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;
using LibraryManagementSystem.API.Constants;

namespace LibraryManagementSystem.API.Controllers
{
    [Authorize(Roles = UserRoles.Admin)]
    [ApiController]
    [Route("api/[controller]")]
    public class MembersController : ControllerBase
    {
        private readonly IMemberService _memberService;

        public MembersController(IMemberService memberService)
        {
            _memberService = memberService;
        }

        // GET : api/members
        // GET : api/members?searchTerm=rahul
        // GET : api/members? isActive = true
        // GET : api/members? membershipFrom = 2026 - 12 - 01
        [HttpGet]
        public async Task<IActionResult> GetAllMembers([FromQuery] MemberSearchDto filter)
        {
            var members = await _memberService.SearchMembersAsync(filter);

            return Ok(members);
        }

        // GET: api/members/{id}
        [HttpGet("{id:int}")]
        public async Task<IActionResult> GetMemberById(int id)
        {
            if(id <= 0)
            {
                return BadRequest(new
                {
                    message = "Invalid member ID."
                });
            }

            var member = await _memberService.GetMemberByIdAsync(id);

            if(member == null)
            {
                return NotFound(new
                {
                    message = "Member not found."
                });
            }

            return Ok(member);
        }

        // POST: api/members
        [HttpPost]
        public async Task<IActionResult> CreateMember([FromBody] CreateMemberDto dto)
        {
            try
            {
                var member = await _memberService.CreateMemberAsync(dto);

                return CreatedAtAction(
                    nameof(GetMemberById),
                    new { id = member.Id },
                    member);
            }
            catch(InvalidOperationException ex)
            {
                return Conflict(new
                {
                    message = ex.Message
                });
            }
        }

        // PUT: api/members/{id}
        [HttpPut("{id:int}")]
        public async Task<IActionResult> UpdateMember(int id, [FromBody] UpdateMemberDto dto)
        {
            if(id <= 0)
            {
                return BadRequest(new
                {
                    message = "Invalid member ID."
                });
            }

            try
            {
                var member = await _memberService.UpdateMemberAsync(id, dto);

                if(member == null)
                {
                    return NotFound(new
                    {
                        message = "Member not found."
                    });
                }

                return Ok(member);
            }
            catch (InvalidOperationException ex)
            {
                return Conflict(new
                {
                    message = ex.Message
                });
            }
        }

        // PATCH: api/members/{id}/deactivate
        [HttpPatch("{id:int}/deactivate")]
        public async Task<IActionResult> DeactivateMember(int id)
        {
            if(id <= 0)
            {
                return BadRequest(new
                {
                    message = "Invalid member ID."
                });
            }

            bool updated = await _memberService.SetMemberStatusAsync(id, false);

            if(!updated)
            {
                return NotFound(new
                {
                    message = "Member not found."
                });
            }

            return Ok(new
            {
                message = "Member deactivated successfully."
            });
        }

        // PATCH: api/members/{id}/activate
        [HttpPatch("{id:int}/activate")]
        public async Task<IActionResult> ActivateMember(int id)
        {
            if(id <= 0)
            {
                return BadRequest(new
                {
                    message = "Invalid member ID."
                });
            }

            bool updated = await _memberService.SetMemberStatusAsync(id, true);

            if(!updated)
            {
                return NotFound(new
                {
                    message = "Member not found."
                });
            }

            return Ok(new
            {
                message = "Member activated successfully."
            });
        }
    }
}

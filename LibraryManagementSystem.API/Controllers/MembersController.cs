
using LibraryManagementSystem.API.Constants;
using LibraryManagementSystem.API.DTOs.Common;
using LibraryManagementSystem.API.DTOs.Members;
using LibraryManagementSystem.API.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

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

        // GET: api/members
        [HttpGet]
        public async Task<IActionResult> GetAllMembers(
            [FromQuery] MemberSearchDto filter)
        {
            var members = await _memberService.SearchMembersAsync(filter);

            return Ok(members);
        }

        // GET: api/members/{id}
        [HttpGet("{id:int}")]
        public async Task<IActionResult> GetMemberById(int id)
        {
            if (id <= 0)
            {
                return BadRequest(new ApiErrorResponseDto
                {
                    Message = "Invalid member ID.",
                    StatusCode = 400
                });
            }

            var member = await _memberService.GetMemberByIdAsync(id);

            if (member == null)
            {
                return NotFound(new ApiErrorResponseDto
                {
                    Message = "Member not found.",
                    StatusCode = 404
                });
            }

            return Ok(member);
        }

        // POST: api/members
        [HttpPost]
        public async Task<IActionResult> CreateMember(
            [FromBody] CreateMemberDto dto)
        {
            var member = await _memberService.CreateMemberAsync(dto);

            return CreatedAtAction(
                nameof(GetMemberById),
                new { id = member.Id },
                member);
        }

        // PUT: api/members/{id}
        [HttpPut("{id:int}")]
        public async Task<IActionResult> UpdateMember(
            int id,
            [FromBody] UpdateMemberDto dto)
        {
            if (id <= 0)
            {
                return BadRequest(new ApiErrorResponseDto
                {
                    Message = "Invalid member ID.",
                    StatusCode = 400
                });
            }

            var member = await _memberService.UpdateMemberAsync(id, dto);

            if (member == null)
            {
                return NotFound(new ApiErrorResponseDto
                {
                    Message = "Member not found.",
                    StatusCode = 404
                });
            }

            return Ok(member);
        }

        // PATCH: api/members/{id}/deactivate
        [HttpPatch("{id:int}/deactivate")]
        public async Task<IActionResult> DeactivateMember(int id)
        {
            if (id <= 0)
            {
                return BadRequest(new ApiErrorResponseDto
                {
                    Message = "Invalid member ID.",
                    StatusCode = 400
                });
            }

            bool updated =
                await _memberService.SetMemberStatusAsync(id, false);

            if (!updated)
            {
                return NotFound(new ApiErrorResponseDto
                {
                    Message = "Member not found.",
                    StatusCode = 404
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
            if (id <= 0)
            {
                return BadRequest(new ApiErrorResponseDto
                {
                    Message = "Invalid member ID.",
                    StatusCode = 400
                });
            }

            bool updated =
                await _memberService.SetMemberStatusAsync(id, true);

            if (!updated)
            {
                return NotFound(new ApiErrorResponseDto
                {
                    Message = "Member not found.",
                    StatusCode = 404
                });
            }

            return Ok(new
            {
                message = "Member activated successfully."
            });
        }
    }
}

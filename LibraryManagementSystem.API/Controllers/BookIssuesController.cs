
using LibraryManagementSystem.API.Constants;
using LibraryManagementSystem.API.DTOs.BookIssues;
using LibraryManagementSystem.API.DTOs.Common;
using LibraryManagementSystem.API.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace LibraryManagementSystem.API.Controllers
{
    [Authorize(Roles = UserRoles.Admin)]
    [ApiController]
    [Route("api/[controller]")]
    public class BookIssuesController : ControllerBase
    {
        private readonly IBookIssueService _bookIssueService;

        public BookIssuesController(IBookIssueService bookIssueService)
        {
            _bookIssueService = bookIssueService;
        }

        // GET: api/bookissues
        [HttpGet]
        public async Task<IActionResult> GetAllIssues(
            [FromQuery] BookIssueSearchDto filter)
        {
            var issues =
                await _bookIssueService.SearchIssuesAsync(filter);

            return Ok(issues);
        }

        // GET: api/bookissues/{id}
        [HttpGet("{id:int}")]
        public async Task<IActionResult> GetIssueById(int id)
        {
            if (id <= 0)
            {
                return BadRequest(new ApiErrorResponseDto
                {
                    Message = "Invalid issue ID.",
                    StatusCode = 400
                });
            }

            var issue = await _bookIssueService.GetIssueByIdAsync(id);

            if (issue == null)
            {
                return NotFound(new ApiErrorResponseDto
                {
                    Message = "Issue record not found.",
                    StatusCode = 404
                });
            }

            return Ok(issue);
        }

        // POST: api/bookissues
        [HttpPost]
        public async Task<IActionResult> IssueBook(
            [FromBody] CreateBookIssueDto dto)
        {
            var issue = await _bookIssueService.IssueBookAsync(dto);

            return CreatedAtAction(
                nameof(GetIssueById),
                new { id = issue.Id },
                issue);
        }

        // POST: api/bookissues/{id}/return
        [HttpPost("{id:int}/return")]
        public async Task<IActionResult> ReturnBook(int id)
        {
            if (id <= 0)
            {
                return BadRequest(new ApiErrorResponseDto
                {
                    Message = "Invalid issue ID.",
                    StatusCode = 400
                });
            }

            var issue =
                await _bookIssueService.ReturnBookAsync(id);

            return Ok(issue);
        }
    }
}

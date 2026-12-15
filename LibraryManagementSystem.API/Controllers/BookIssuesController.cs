using LibraryManagementSystem.API.Constants;
using LibraryManagementSystem.API.DTOs.BookIssues;
using LibraryManagementSystem.API.Interfaces;
using LibraryManagementSystem.API.Models;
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

        // GET : api/bookissues
        // GET : api/bookissues? searchTerm = rahul
        // GET : api/bookissues? status = Issued
        // GET : api/bookissues? isOverdue = true
        [HttpGet]
        public async Task<IActionResult> GetAllIssues([FromQuery] BookIssueSearchDto filter)
        {
            var issues = await _bookIssueService.SearchIssuesAsync(filter);

            return Ok(issues);
        }

        // GET: api/bookissues/{id}
        [HttpGet("{id:int}")]
        public async Task<IActionResult> GetIssueById(int id)
        {
            if(id <= 0)
            {
                return BadRequest(new
                {
                    message = "Invalid issue ID."
                });
            }

            var issue = await _bookIssueService.GetIssueByIdAsync(id);

            if(issue == null)
            {
                return NotFound(new
                {
                    message = "Issue record not found."
                });
            }

            return Ok(issue);
        }

        // POST: api/bookissues
        [HttpPost]
        public async Task<IActionResult> IssueBook([FromBody] CreateBookIssueDto dto)
        {
            try
            {
                var issue = await _bookIssueService.IssueBookAsync(dto);

                return CreatedAtAction(
                    nameof(GetIssueById),
                    new { id = issue.Id },
                    issue);
            }
            catch(KeyNotFoundException ex)
            {
                return NotFound(new
                {
                    message = ex.Message
                });
            }
            catch(InvalidOperationException ex)
            {
                return Conflict(new
                {
                    message = ex.Message
                });
            }
        }

        // POST: api/bookissues/{id}/return
        [HttpPost("{id:int}/return")]
        public async Task<IActionResult> ReturnBook(int id)
        {
            if(id <= 0)
            {
                return BadRequest(new
                {
                    message = "Invalid issue ID."
                });
            }

            try
            {
                var issue = await _bookIssueService.ReturnBookAsync(id);

                return Ok(issue);
            }
            catch(KeyNotFoundException ex)
            {
                return NotFound(new
                {
                    message = ex.Message
                });
            }
            catch(InvalidOperationException ex)
            {
                return Conflict(new
                {
                    message = ex.Message
                });
            }
        }

    }
}

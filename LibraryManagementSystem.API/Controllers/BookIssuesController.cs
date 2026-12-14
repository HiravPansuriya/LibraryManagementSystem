using LibraryManagementSystem.API.DTOs.BookIssues;
using LibraryManagementSystem.API.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace LibraryManagementSystem.API.Controllers
{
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
        public async Task<IActionResult> GetAllIssues()
        {
            var issues = await _bookIssueService.GetAllIssuesAsync();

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
    }
}

using LibraryManagementSystem.API.Data;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace LibraryManagementSystem.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class HealthController : ControllerBase
    {
        private readonly LibraryDbContext _context;

        public HealthController(LibraryDbContext context)
        {
            _context = context;
        }

        [HttpGet]
        public async Task<IActionResult> Get()
        {
            bool databaseConnected =
                await _context.Database.CanConnectAsync();

            if (!databaseConnected)
            {
                return StatusCode(503, new
                {
                    success = false,
                    message = "Database connection failed."
                });
            }

            return Ok(new
            {
                success = true,
                message = "Library Management API is running!",
                database = "Connected"
            });
        }
    }
}
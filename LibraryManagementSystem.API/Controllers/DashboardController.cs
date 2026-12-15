using LibraryManagementSystem.API.Constants;
using LibraryManagementSystem.API.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace LibraryManagementSystem.API.Controllers
{
    [Authorize]
    [ApiController]
    [Route("api/[controller]")]
    public class DashboardController : ControllerBase
    {
        private readonly IDashboardService _dashboardService;

        public DashboardController(IDashboardService dashboardService)
        {
            _dashboardService = dashboardService;
        }

        // ADMIN ONLY
        // GET: api/dashboard/summary
        [Authorize(Roles = UserRoles.Admin)]
        [HttpGet("summary")]
        public async Task<IActionResult> GetSummary()
        {
            var summary = await _dashboardService.GetSummaryAsync();

            return Ok(summary);
        }

        // ADMIN ONLY
        // GET: api/dashboard/analytics
        [Authorize(Roles = UserRoles.Admin)]
        [HttpGet("analytics")]
        public async Task<IActionResult> GetAnalytics()
        {
            var analytics = await _dashboardService.GetAnalyticsAsync();

            return Ok(analytics);
        }

        // ADMIN ONLY
        // GET: api/dashboard/recent-activities
        [Authorize(Roles = UserRoles.Admin)]
        [HttpGet("recent-activities")]
        public async Task<IActionResult> GetRecentActivities()
        {
            var activities =
                await _dashboardService.GetRecentActivitiesAsync();

            return Ok(activities);
        }

        // MEMBER ONLY
        // GET: api/dashboard/member
        [Authorize(Roles = UserRoles.Member)]
        [HttpGet("member")]
        public async Task<IActionResult> GetMemberDashboard()
        {
            var email = User.FindFirstValue(ClaimTypes.Email);

            if (string.IsNullOrWhiteSpace(email))
            {
                return Unauthorized();
            }

            var dashboard =
                await _dashboardService.GetMemberDashboardAsync(email);

            if (dashboard == null)
            {
                return NotFound(
                    "No active library member record was found for this account.");
            }

            return Ok(dashboard);
        }
    }
}
using IssueTrackerAPI.DTOs;
using IssueTrackerAPI.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace IssueTrackerAPI.Controllers
{
    [ApiController]
    [Route("api/dashboard")]
    public class DashboardController(IDashboardService dashboard) : ControllerBase
    {
        private readonly IDashboardService _dashboard = dashboard;

        [Authorize]
        [HttpGet("assignedToMe")]
        public async Task<IActionResult> AssignedTickets()
        {
            var userEmail = HttpContext.User.Identity?.Name;
            if (string.IsNullOrEmpty(userEmail))
                return Unauthorized();

            var assignedTickets = await _dashboard.AssignedTicketsAsync(userEmail, HttpContext.RequestAborted);
            return Ok(assignedTickets);
        }

        [Authorize]
        [HttpGet("total")]
        public async Task<IActionResult> TotalTickets()
        {
            var count = await _dashboard.TotalTicketsAsync(HttpContext.RequestAborted);
            return Ok(count);
        }

        [Authorize]
        [HttpGet("open")]
        public async Task<IActionResult> TotalOpenTickets()
        {
            var count = await _dashboard.TotalOpenTicketsAsync(HttpContext.RequestAborted);
            return Ok(count);
        }

        [Authorize]
        [HttpGet("close")]
        public async Task<IActionResult> TotalClosedTickets()
        {
            var count = await _dashboard.TotalClosedTicketsAsync(HttpContext.RequestAborted);
            return Ok(count);
        }
        [Authorize]
        [HttpGet("projects")]
        public async Task<IActionResult> TotalProjects()
        {
            var count = await _dashboard.TotalProjectsAsync(HttpContext.RequestAborted);
            return Ok(count);
        }
    }
}

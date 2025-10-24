using IssueTrackerAPI.DTOs;
using IssueTrackerAPI.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace IssueTrackerAPI.Controllers
{
    [ApiController]
    [Route("api/dashboard")]
    public class DashboardController(AppDbContext context) : ControllerBase
    {
        private readonly AppDbContext _context = context;

        [Authorize] 
        [HttpGet("/assignedToMe")]
        public async Task<IActionResult> AssignedTickets()
        {
            //Check with user Id, 2 users can have same name    
            var assignedTickets = await _context.Tickets.Where(x => x.AssignedTo.Name == HttpContext.User.Identity.Name).ToListAsync();
            return Ok(assignedTickets);
        }


        [Authorize] 
        [HttpGet("/")]
        public async Task<IActionResult> TotalTickets(TicketCreateDTO ticketDto)
        {
            var tickets = await _context.Tickets
                .ToListAsync();
            return Ok(tickets.Count());
        }
        [Authorize] 
        [HttpGet("/open")]
        public async Task<IActionResult> TotalOpenTickets()
        {
            var openTickets = await _context.Tickets.Where(x => x.Status.Equals("Todo")).ToListAsync();
            return Ok(openTickets.Count());
        }
        [Authorize] 
        [HttpGet("/close")]
        public async Task<IActionResult> TotalClosedTickets()
        {
            var openTickets = await _context.Tickets.Where(x => x.Status.Equals("Completed")).ToListAsync();
            return Ok(openTickets.Count());
        }
        [Authorize] 
        [HttpGet("/projects")]
        public async Task<IActionResult> TotalProjects()
        {
            var projects = await _context.Projects.ToListAsync();
            return Ok(projects.Count());
        }
    }
}

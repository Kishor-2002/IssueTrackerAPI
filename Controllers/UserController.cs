using IssueTrackerAPI.DTOs;
using IssueTrackerAPI.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

[ApiController]
[Route("api/users")]
public class UserController : ControllerBase
{
    private readonly AppDbContext _context;

    public UserController(AppDbContext context)
    {
        _context = context;
    }


    [Authorize]
    [HttpGet]
    public async Task<IActionResult> GetUsers()
    {
        var users = await _context.Users
            .Select(u => new
            {
                u.Id,
                u.Name,
                u.Email,
                u.Role
            })
            .ToListAsync();

        return Ok(users);
    }
    [HttpGet("{userId}/tickets")]
    public async Task<IActionResult> GetTicketByUser(int userId)
    {
        var ticket = await _context.Tickets
            .Include(t => t.Project)
            .Include(t => t.AssignedTo)
            .FirstOrDefaultAsync(t => t.AssignedToId == userId);

        if (ticket == null) return NotFound();

        var response = new TicketResponseDTO
        {
            Id = ticket.Id,
            Title = ticket.Title,
            Status = ticket.Status,
            ProjectName = ticket?.Project?.Name,
            AssignedToEmail = ticket?.AssignedTo?.Email
        };

        return Ok(response);
    }
}


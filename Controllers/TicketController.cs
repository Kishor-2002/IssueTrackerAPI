using IssueTrackerAPI.DTOs;
using IssueTrackerAPI.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Components.Web;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Net.Sockets;

namespace IssueTrackerAPI.Controllers
{
    [ApiController]
    [Route("api/tickets")]
    public class TicketController : ControllerBase
    {
        private readonly AppDbContext _context;
        public TicketController(AppDbContext context)
        {
            _context = context;
        }
        [Authorize(Roles = "admin")]
        [HttpPost("Create")]
        public async Task<IActionResult> Create(TicketCreateDTO ticketDto)
        {
            if (string.IsNullOrWhiteSpace(ticketDto.Title) || string.IsNullOrWhiteSpace(ticketDto.Description))
            {
                return BadRequest("Title and Description cannot be empty.");
            }
            Ticket ticket = new Ticket()
            {
                Title = ticketDto.Title,
                Description = ticketDto.Description,
                AssignedTo = ticketDto.AssignedToId != 0
                    ? await _context.Users.FirstOrDefaultAsync(x => x.Id == ticketDto.AssignedToId)
                    : await _context.Users.FirstOrDefaultAsync(x => x.Email.Equals("kishoradministrator001@gmail.com")),
                AssignedToId = (int)(ticketDto.AssignedToId != 0 ? ticketDto.AssignedToId : null), // Make sure to set this to null if not assigned
                Project = await _context.Projects.FirstOrDefaultAsync(x => x.Id == ticketDto.ProjectId),
                ProjectId = ticketDto.ProjectId,
                Status = "ToDo", // Default status
                Comments = new List<TicketComment>()
            };

            _context.Tickets.Add(ticket);
            await _context.SaveChangesAsync();
            return Ok(ticket);
        }
        [Authorize] 
        [HttpGet]
        public async Task<IActionResult> GetTickets()
        {
            var ticket = await _context.Tickets
                .Include(t => t.Project)
                .Include(t => t.AssignedTo)
                .Include(t => t.Comments) // Include comments if needed
                .ToListAsync();

            if (ticket == null) return NotFound();

            List<TicketResponseDTO> response = ticket.Select(t => new TicketResponseDTO
            {
                Id = t.Id,
                Title = t.Title,
                Status = t.Status,
                ProjectName = t?.Project?.Name,
                AssignedToEmail = t?.AssignedTo?.Email
            }).ToList();    

            return Ok(response);
        }
        [Authorize]
        [HttpGet("{id}")]
        public async Task<IActionResult> GetTicketById(int id)
        {
            var ticket = await _context.Tickets
                .Include(t => t.Project)
                .Include(t => t.AssignedTo)
                .Include(t => t.Comments) // Include comments if needed
                .FirstOrDefaultAsync(t => t.Id == id);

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

        [Authorize(Roles = "admin,developer")]
        [HttpPatch("update/{id}")]
        public async Task<IActionResult> UpdateTickets(TicketDTO ticketDto, int id) 
        {
            try
            {
                var ticket = await _context.Tickets.FindAsync(ticketDto.Id);
                if (ticket == null)
                    return NotFound("Ticket not found.");

                var assignToUser = await _context.Users.FindAsync(id);

                if (assignToUser == null)
                    return BadRequest("User not found.");
                ticket.AssignedToId = ticketDto.AssignedToId; // Ensure AssignedToId is set correctly
                ticket.AssignedTo = ticketDto.AssignedToId != 0
                    ? await _context.Users.FirstOrDefaultAsync(x => x.Id == ticketDto.AssignedToId)
                    : await _context.Users.FirstOrDefaultAsync(x => x.Email.Equals("kishoradministrator001@gmail.com"));
                ticket.Title = ticketDto.Title;
                ticket.Description = ticketDto.Description;
                ticket.Status = ticketDto.Status??ticket.Status;
                ticket.ProjectId = ticketDto.ProjectId; // Ensure ProjectId is set correctly
                ticket.Project = await _context.Projects.FindAsync(ticketDto.ProjectId);
                await _context.SaveChangesAsync();

                return Ok(ticket);
            }
            catch (Exception ex)
            {
                return BadRequest($"Error updating ticket: {ex.Message}");
            }
        }
        [HttpGet("assign/currentuser")]
        public async Task<IActionResult> AssignedToMe()
        {
            return _context.Tickets.Where(x => x.AssignedTo.Email == HttpContext.User.Identity.Name).ToList() switch
            {
                var tickets when tickets.Any() => Ok(tickets),
                _ => NotFound("No tickets assigned to you.")
            };
        }
        [HttpPatch("{id}/status")]
        [Authorize(Roles = "admin,developer")]
        public async Task<IActionResult> UpdateTicketStatus(int id,[FromBody] UpdateStatusDTO updateStatusDTO)
        {
            var ticket = await _context.Tickets.FindAsync(id);
            if (ticket == null)
                return NotFound("Ticket not found.");
            // Validate status
            if (!new[] { "ToDo", "InProgress", "Done" }.Contains(updateStatusDTO.Status))
                return BadRequest("Invalid status.");
            ticket.Status = updateStatusDTO.Status;
            await _context.SaveChangesAsync();
            return Ok(ticket);
        }
        [HttpPost("{ticketId}/comments")]
        public async Task<IActionResult> AddComments(int ticketId, [FromBody] CommentCreateDTO ticketComment)
        {
            try
            {
                var ticket = await _context.Tickets.FindAsync(ticketId);
                //return Ok(ticket+" "+ ticketId);
                if (ticket == null)
                    return NotFound("Ticket not found.");
                if (ticket.Comments == null)
                    ticket.Comments = new List<TicketComment>(); // Initialize if null
                ticket.Comments.Add(new TicketComment
                {
                    Content = ticketComment.Content,
                    CreatedAt = DateTime.UtcNow,
                    Author = HttpContext.User.Identity.Name, 
                    Ticket = ticket,
                    TicketId = ticket.Id
                });
                await _context.SaveChangesAsync();
                return Ok(ticket);
            }
            catch (Exception ex)
            {
                return BadRequest($"Error adding comment: {ex.Message}");
            }
        }
        [HttpGet("{ticketId}/comments")]
        public async Task<IActionResult> GetCommentsForTicket(  int ticketId)
        {
            var ticketComment = await _context.TicketComments
                .Where(x=>x.TicketId == ticketId).ToListAsync();
            if (ticketComment == null)
                return NotFound("Ticket not found.");
            return Ok(ticketComment);
        }
        [Authorize(Roles = "admin")]
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteTicket(int id)
        {
            var ticket = await _context.Tickets.FindAsync(id);
            if (ticket == null) return NotFound();

            if(HttpContext.User.IsInRole("admin") == false)
            {
                return Forbid("Only admins can delete tickets.");
            }
            _context.Tickets.Remove(ticket);
            await _context.SaveChangesAsync();
            return Ok("Ticket deleted");
        }

        [HttpGet("filter")]
        public async Task<IActionResult> GetReqTickets([FromQuery] string? status, [FromQuery] int? assignedTo, [FromQuery] int? projectId)
        {
            var tickets = await _context.Tickets
                .Include(t => t.Project)
                .Include(t => t.AssignedTo)
                .Where(t =>
                    (string.IsNullOrEmpty(status) || t.Status == status) &&
                    (!assignedTo.Equals("") || t.AssignedToId == assignedTo) &&
                    (!projectId.Equals("") || t.ProjectId == projectId))
                .ToListAsync();

        return Ok(tickets);
        }
    }
}

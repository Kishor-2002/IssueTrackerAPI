using IssueTrackerAPI.DTOs;
using IssueTrackerAPI.Models;
using IssueTrackerAPI.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace IssueTrackerAPI.Controllers
{
    [ApiController]
    [Route("api/tickets")]
    public class TicketController : ControllerBase
    {
        private readonly ITicketService _tickets;

        public TicketController(ITicketService tickets)
        {
            _tickets = tickets;
        }

        [Authorize(Roles = "admin")]
        [HttpPost("Create")]
        public async Task<IActionResult> Create(TicketCreateDTO ticketDto)
        {
            try
            {
                var ticket = await _tickets.CreateAsync(ticketDto, HttpContext.RequestAborted);
                return Ok(ticket);
            }
            catch (ArgumentException ex)
            {
                return BadRequest(ex.Message);
            }
            catch (InvalidOperationException ex)
            {
                return BadRequest(ex.Message);
            }
        }
        [Authorize] 
        [HttpGet]
        public async Task<IActionResult> GetTickets()
        {
            var response = await _tickets.GetAllAsync(HttpContext.RequestAborted);
            return Ok(response);
        }
        [Authorize]
        [HttpGet("{id}")]
        public async Task<IActionResult> GetTicketById(int id)
        {
            var response = await _tickets.GetByIdAsync(id, HttpContext.RequestAborted);
            return response == null ? NotFound() : Ok(response);
        }

        [Authorize(Roles = "admin,developer")]
        [HttpPatch("update/{id}")]
        public async Task<IActionResult> UpdateTickets(TicketDTO ticketDto, int id)
        {
            try
            {
                var updated = await _tickets.UpdateAsync(id, ticketDto, HttpContext.RequestAborted);
                return updated == null ? NotFound("Ticket not found.") : Ok(updated);
            }
            catch (ArgumentException ex)
            {
                return BadRequest(ex.Message);
            }
            catch (InvalidOperationException ex)
            {
                return BadRequest(ex.Message);
            }
        }
        [Authorize]
        [HttpGet("assign/currentuser")]
        public async Task<IActionResult> AssignedToMe()
        {
            var userEmail = HttpContext.User.Identity?.Name;
            if (string.IsNullOrEmpty(userEmail))
                return Unauthorized();

            var tickets = await _tickets.GetAssignedToEmailAsync(userEmail, HttpContext.RequestAborted);

            return tickets.Count > 0 ? Ok(tickets) : NotFound("No tickets assigned to you.");
        }
        [HttpPatch("{id}/status")]
        [Authorize(Roles = "admin,developer")]
        public async Task<IActionResult> UpdateTicketStatus(int id,[FromBody] UpdateStatusDTO updateStatusDTO)
        {
            try
            {
                var ticket = await _tickets.UpdateStatusAsync(id, updateStatusDTO, HttpContext.RequestAborted);
                return ticket == null ? NotFound("Ticket not found.") : Ok(ticket);
            }
            catch (ArgumentException ex)
            {
                return BadRequest(ex.Message);
            }
        }
        [Authorize]
        [HttpPost("{ticketId}/comments")]
        public async Task<IActionResult> AddComments(int ticketId, [FromBody] CommentCreateDTO ticketComment)
        {
            try
            {
                var authorName = HttpContext.User.Identity?.Name ?? "Anonymous";
                var ticket = await _tickets.AddCommentAsync(ticketId, authorName, ticketComment, HttpContext.RequestAborted);
                return ticket == null ? NotFound("Ticket not found.") : Ok(ticket);
            }
            catch (Exception ex)
            {
                return BadRequest($"Error adding comment: {ex.Message}");
            }
        }
        [Authorize]
        [HttpGet("{ticketId}/comments")]
        public async Task<IActionResult> GetCommentsForTicket(int ticketId)
        {
            var ticketComments = await _tickets.GetCommentsAsync(ticketId, HttpContext.RequestAborted);
            return Ok(ticketComments);
        }
        [Authorize(Roles = "admin")]
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteTicket(int id)
        {
            if(HttpContext.User.IsInRole("admin") == false)
            {
                return Forbid("Only admins can delete tickets.");
            }

            var deleted = await _tickets.DeleteAsync(id, HttpContext.RequestAborted);
            return deleted ? Ok("Ticket deleted") : NotFound();
        }

        [Authorize]
        [HttpGet("filter")]
        public async Task<IActionResult> GetReqTickets([FromQuery] string? status, [FromQuery] int? assignedTo, [FromQuery] int? projectId)
        {
            var tickets = await _tickets.FilterAsync(status, assignedTo, projectId, HttpContext.RequestAborted);
            return Ok(tickets);
        }
    }
}

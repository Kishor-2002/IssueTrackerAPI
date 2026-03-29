using IssueTrackerAPI.DTOs;
using IssueTrackerAPI.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

[ApiController]
[Route("api/users")]
public class UserController : ControllerBase
{
    private readonly IUserService _users;

    public UserController(IUserService users)
    {
        _users = users;
    }


    [Authorize]
    [HttpGet]
    public async Task<IActionResult> GetUsers()
    {
        var users = await _users.GetUsersAsync(HttpContext.RequestAborted);
        return Ok(users);
    }
    [Authorize]
    [HttpGet("{userId}/tickets")]
    public async Task<IActionResult> GetTicketByUser(int userId)
    {
        var ticket = await _users.GetFirstTicketByUserAsync(userId, HttpContext.RequestAborted);
        return ticket == null ? NotFound() : Ok(ticket);
    }
}


using IssueTrackerAPI.DTOs;
using IssueTrackerAPI.Services;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;


[ApiController]
[Route("auth/")]
public class AuthController : ControllerBase
{
    private readonly IAuthService _authService;

    public AuthController(IAuthService authService)
    {
        _authService = authService;
    }
    [HttpGet("debug")]
    public IActionResult Debug()
    {
        return Ok(new
        {
            IsAuth = User.Identity?.IsAuthenticated,
            Name = User.Identity?.Name,
            Role = User.Claims.FirstOrDefault(c => c.Type == ClaimTypes.Role)?.Value
        });
    }
    [HttpPost("register")]
    public async Task<IActionResult> Register(UserDTO request)
    {
        try
        {
            await _authService.RegisterAsync(request, HttpContext.RequestAborted);
            return Ok("User registered successfully");
        }
        catch (InvalidOperationException ex)
        {
            return BadRequest(ex.Message);
        }
    }

    [HttpPost("login")]
    public async Task<IActionResult> Login(LoginDTO request)
    {
        try
        {
            var token = await _authService.LoginAsync(request, HttpContext.RequestAborted);
            return Ok(new { token });
        }
        catch (UnauthorizedAccessException ex)
        {
            return Unauthorized(ex.Message);
        }
    }
}

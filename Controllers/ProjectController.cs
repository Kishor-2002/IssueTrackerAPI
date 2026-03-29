using IssueTrackerAPI.DTOs;
using IssueTrackerAPI.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

[ApiController]
[Route("api/projects")]
public class ProjectController : ControllerBase
{
    private readonly IProjectService _projects;

    public ProjectController(IProjectService projects)
    {
        _projects = projects;
    }

    [Authorize(Roles = "admin")] 
    [HttpPost("create")]
    public async Task<IActionResult> Create(ProjectCreateDTO projectDto)
    {
        try
        {
            var project = await _projects.CreateAsync(projectDto, HttpContext.RequestAborted);
            return Ok(project);
        }catch (Exception ex)
        {
            return BadRequest($"Message : {ex.Message}");
        }

    }
    [Authorize] 
    [HttpGet("{projectId}/tickets")]
    public async Task<IActionResult> GetTicketsByProject(int projectId )
    {
        var response = await _projects.GetTicketsByProjectAsync(projectId, HttpContext.RequestAborted);
        return response == null ? NotFound($"Project with ID {projectId} not found.") : Ok(response);
    }
    [Authorize]
    [HttpGet]
    public async Task<IActionResult> GetProjects()
    {
        try
        {
            var response = await _projects.GetProjectsAsync(HttpContext.RequestAborted);
            return Ok(response);
        }
        catch (Exception ex)
        {
            return BadRequest(new
            {
                StatusCode = 500,
                Message = "An error occurred while retrieving projects",
                Error = ex.Message,
                TimestampAttribute = DateTime.UtcNow
            });
        }
    }
}

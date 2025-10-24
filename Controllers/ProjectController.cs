using IssueTrackerAPI.DTOs;
using IssueTrackerAPI.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.ComponentModel.DataAnnotations;


[ApiController]
[Route("api/projects")]
public class ProjectController : ControllerBase
{
    private readonly AppDbContext _context;

    public ProjectController(AppDbContext context)
    {
        _context = context;
    }

    [Authorize(Roles = "admin")] 
    [HttpPost("create")]
    public async Task<IActionResult> Create(ProjectCreateDTO projectDto)
    {
        try
        {
            if(string.IsNullOrWhiteSpace(projectDto.Name))
            {
                throw new Exception("Project name cannot be empty."+projectDto.Name +"Name");
            }
            if(_context.Projects.Any(p => p.Name == projectDto.Name))
            {
                throw new Exception("Project with this name already exists.");
            }
            var project = new Project
            {
                Name = projectDto.Name
            };
            _context.Projects.Add(project);
            await _context.SaveChangesAsync();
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

        var project = await _context.Projects
            .Include(p => p.Tickets)
            .ThenInclude(t => t.AssignedTo)
            .FirstOrDefaultAsync(p => p.Id == projectId);
        if(project == null)
        {
            return NotFound($"Project with ID {projectId} not found.");
        }
        var response = new
        {
            projectName = project.Name,
            tickets = project.Tickets.Select(t => new
            {
                t.Id,
                t.Title,
                t.Description,
                AssignedTo = t.AssignedTo?.Name
            })
        };  
        return Ok(response);
    }
    [Authorize] 
    [HttpGet]
    public async Task<IActionResult> GetProjects()
    {
        try
        {
            var projects = _context.Projects
                            .Include(x=>x.Tickets)
                            .ToListAsync();
            var response = new
            {
                StatusCode = 200,
                Message = "Projects retrieved successfully",
                TimestampAttribute = DateTime.UtcNow,
                projects
            };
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

using IssueTrackerAPI.DTOs;
using IssueTrackerAPI.Models;
using Microsoft.EntityFrameworkCore;

namespace IssueTrackerAPI.Services;

public sealed class ProjectService : IProjectService
{
    private readonly AppDbContext _context;

    public ProjectService(AppDbContext context)
    {
        _context = context;
    }

    public async Task<Project> CreateAsync(ProjectCreateDTO dto, CancellationToken ct = default)
    {
        if (string.IsNullOrWhiteSpace(dto.Name))
            throw new ArgumentException("Project name cannot be empty.");

        if (await _context.Projects.AnyAsync(p => p.Name == dto.Name, ct))
            throw new InvalidOperationException("Project with this name already exists.");

        var project = new Project
        {
            Name = dto.Name
        };
        _context.Projects.Add(project);
        await _context.SaveChangesAsync(ct);
        return project;
    }

    public async Task<object?> GetTicketsByProjectAsync(int projectId, CancellationToken ct = default)
    {
        var project = await _context.Projects
            .Include(p => p.Tickets)
            .ThenInclude(t => t.AssignedTo)
            .FirstOrDefaultAsync(p => p.Id == projectId, ct);

        if (project == null) return null;

        return new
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
    }

    public async Task<object> GetProjectsAsync(CancellationToken ct = default)
    {
        var projects = await _context.Projects
            .Include(x => x.Tickets)
            .ToListAsync(ct);

        return new
        {
            StatusCode = 200,
            Message = "Projects retrieved successfully",
            TimestampAttribute = DateTime.UtcNow,
            projects
        };
    }

    public Task<int> CountAsync(CancellationToken ct = default) =>
        _context.Projects.CountAsync(ct);
}


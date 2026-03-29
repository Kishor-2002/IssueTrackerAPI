using IssueTrackerAPI.DTOs;
using IssueTrackerAPI.Models;

namespace IssueTrackerAPI.Services;

public interface IProjectService
{
    Task<Project> CreateAsync(ProjectCreateDTO dto, CancellationToken ct = default);
    Task<object?> GetTicketsByProjectAsync(int projectId, CancellationToken ct = default);
    Task<object> GetProjectsAsync(CancellationToken ct = default);
    Task<int> CountAsync(CancellationToken ct = default);
}


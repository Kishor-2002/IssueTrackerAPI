using Microsoft.EntityFrameworkCore;

namespace IssueTrackerAPI.Services;

public sealed class DashboardService : IDashboardService
{
    private readonly AppDbContext _context;

    public DashboardService(AppDbContext context)
    {
        _context = context;
    }

    public async Task<List<object>> AssignedTicketsAsync(string userEmail, CancellationToken ct = default)
    {
        return await _context.Tickets
            .Include(t => t.AssignedTo)
            .Include(t => t.Project)
            .Where(t => t.AssignedTo != null && t.AssignedTo.Email == userEmail)
            .Select(t => (object)t)
            .ToListAsync(ct);
    }

    public Task<int> TotalTicketsAsync(CancellationToken ct = default) =>
        _context.Tickets.CountAsync(ct);

    public Task<int> TotalOpenTicketsAsync(CancellationToken ct = default) =>
        _context.Tickets.CountAsync(x => x.Status == "ToDo", ct);

    public Task<int> TotalClosedTicketsAsync(CancellationToken ct = default) =>
        _context.Tickets.CountAsync(x => x.Status == "Done", ct);

    public Task<int> TotalProjectsAsync(CancellationToken ct = default) =>
        _context.Projects.CountAsync(ct);
}


using IssueTrackerAPI.DTOs;
using Microsoft.EntityFrameworkCore;

namespace IssueTrackerAPI.Services;

public sealed class UserService : IUserService
{
    private readonly AppDbContext _context;

    public UserService(AppDbContext context)
    {
        _context = context;
    }

    public async Task<List<object>> GetUsersAsync(CancellationToken ct = default)
    {
        return await _context.Users
            .Select(u => new
            {
                u.Id,
                u.Name,
                u.Email,
                u.Role
            })
            .Cast<object>()
            .ToListAsync(ct);
    }

    public async Task<object?> GetFirstTicketByUserAsync(int userId, CancellationToken ct = default)
    {
        var ticket = await _context.Tickets
            .Include(t => t.Project)
            .Include(t => t.AssignedTo)
            .FirstOrDefaultAsync(t => t.AssignedToId == userId, ct);

        if (ticket == null) return null;

        return new TicketResponseDTO
        {
            Id = ticket.Id,
            Title = ticket.Title,
            Status = ticket.Status,
            ProjectName = ticket.Project?.Name ?? string.Empty,
            AssignedToEmail = ticket.AssignedTo?.Email ?? string.Empty
        };
    }
}


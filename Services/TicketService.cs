using IssueTrackerAPI.DTOs;
using IssueTrackerAPI.Models;
using Microsoft.EntityFrameworkCore;

namespace IssueTrackerAPI.Services;

public sealed class TicketService : ITicketService
{
    private readonly AppDbContext _context;
    private readonly IConfiguration _config;

    public TicketService(AppDbContext context, IConfiguration config)
    {
        _context = context;
        _config = config;
    }

    public async Task<Ticket> CreateAsync(TicketCreateDTO dto, CancellationToken ct = default)
    {
        if (string.IsNullOrWhiteSpace(dto.Title) || string.IsNullOrWhiteSpace(dto.Description))
            throw new ArgumentException("Title and Description cannot be empty.");

        var project = await _context.Projects.FirstOrDefaultAsync(x => x.Id == dto.ProjectId, ct);
        if (project == null)
            throw new InvalidOperationException("Project not found.");

        var assignedTo = await ResolveAssigneeAsync(dto.AssignedToId, ct);

        var ticket = new Ticket
        {
            Title = dto.Title,
            Description = dto.Description,
            AssignedTo = assignedTo,
            AssignedToId = assignedTo.Id,
            Project = project,
            ProjectId = dto.ProjectId,
            Status = "ToDo",
            Comments = new List<TicketComment>()
        };

        _context.Tickets.Add(ticket);
        await _context.SaveChangesAsync(ct);
        return ticket;
    }

    public async Task<List<TicketResponseDTO>> GetAllAsync(CancellationToken ct = default)
    {
        var tickets = await _context.Tickets
            .Include(t => t.Project)
            .Include(t => t.AssignedTo)
            .Include(t => t.Comments)
            .ToListAsync(ct);

        return tickets.Select(t => new TicketResponseDTO
        {
            Id = t.Id,
            Title = t.Title,
            Status = t.Status,
            ProjectName = t.Project?.Name ?? string.Empty,
            AssignedToEmail = t.AssignedTo?.Email ?? string.Empty
        }).ToList();
    }

    public async Task<TicketResponseDTO?> GetByIdAsync(int id, CancellationToken ct = default)
    {
        var ticket = await _context.Tickets
            .Include(t => t.Project)
            .Include(t => t.AssignedTo)
            .Include(t => t.Comments)
            .FirstOrDefaultAsync(t => t.Id == id, ct);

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

    public async Task<Ticket?> UpdateAsync(int id, TicketDTO dto, CancellationToken ct = default)
    {
        var ticket = await _context.Tickets
            .Include(t => t.AssignedTo)
            .Include(t => t.Project)
            .FirstOrDefaultAsync(t => t.Id == id, ct);

        if (ticket == null) return null;

        var assignee = await ResolveAssigneeAsync(dto.AssignedToId == 0 ? null : dto.AssignedToId, ct);

        ticket.AssignedToId = assignee.Id;
        ticket.AssignedTo = assignee;
        ticket.Title = dto.Title;
        ticket.Description = dto.Description;
        ticket.Status = dto.Status ?? ticket.Status;
        ticket.ProjectId = dto.ProjectId;

        var project = await _context.Projects.FindAsync([dto.ProjectId], ct);
        if (project != null) ticket.Project = project;

        await _context.SaveChangesAsync(ct);
        return ticket;
    }

    public async Task<Ticket?> UpdateStatusAsync(int id, UpdateStatusDTO dto, CancellationToken ct = default)
    {
        var ticket = await _context.Tickets.FindAsync([id], ct);
        if (ticket == null) return null;

        if (!new[] { "ToDo", "InProgress", "Done" }.Contains(dto.Status))
            throw new ArgumentException("Invalid status.");

        ticket.Status = dto.Status;
        await _context.SaveChangesAsync(ct);
        return ticket;
    }

    public async Task<List<Ticket>> GetAssignedToEmailAsync(string email, CancellationToken ct = default)
    {
        return await _context.Tickets
            .Include(t => t.AssignedTo)
            .Include(t => t.Project)
            .Where(t => t.AssignedTo != null && t.AssignedTo.Email == email)
            .ToListAsync(ct);
    }

    public async Task<Ticket?> AddCommentAsync(int ticketId, string authorName, CommentCreateDTO dto, CancellationToken ct = default)
    {
        var ticket = await _context.Tickets
            .Include(t => t.Comments)
            .FirstOrDefaultAsync(t => t.Id == ticketId, ct);

        if (ticket == null) return null;

        ticket.Comments ??= new List<TicketComment>();
        ticket.Comments.Add(new TicketComment
        {
            Content = dto.Content,
            CreatedAt = DateTime.UtcNow,
            Author = authorName,
            Ticket = ticket,
            TicketId = ticket.Id
        });

        await _context.SaveChangesAsync(ct);
        return ticket;
    }

    public async Task<List<TicketComment>> GetCommentsAsync(int ticketId, CancellationToken ct = default)
    {
        return await _context.TicketComments
            .Where(x => x.TicketId == ticketId)
            .ToListAsync(ct);
    }

    public async Task<bool> DeleteAsync(int id, CancellationToken ct = default)
    {
        var ticket = await _context.Tickets.FindAsync([id], ct);
        if (ticket == null) return false;

        _context.Tickets.Remove(ticket);
        await _context.SaveChangesAsync(ct);
        return true;
    }

    public async Task<List<Ticket>> FilterAsync(string? status, int? assignedTo, int? projectId, CancellationToken ct = default)
    {
        return await _context.Tickets
            .Include(t => t.Project)
            .Include(t => t.AssignedTo)
            .Where(t =>
                (string.IsNullOrEmpty(status) || t.Status == status) &&
                (!assignedTo.HasValue || t.AssignedToId == assignedTo.Value) &&
                (!projectId.HasValue || t.ProjectId == projectId.Value))
            .ToListAsync(ct);
    }

    private async Task<User> ResolveAssigneeAsync(int? assignedToId, CancellationToken ct)
    {
        if (assignedToId.HasValue && assignedToId.Value != 0)
        {
            var u = await _context.Users.FirstOrDefaultAsync(x => x.Id == assignedToId.Value, ct);
            return u ?? throw new InvalidOperationException("Assigned user not found.");
        }

        var defaultEmail = _config["DefaultAssignee:Email"] ?? "admin@example.com";
        var assignedTo = await _context.Users.FirstOrDefaultAsync(x => x.Email == defaultEmail, ct)
            ?? await _context.Users.FirstOrDefaultAsync(x => x.Role == "admin", ct);
        return assignedTo ?? throw new InvalidOperationException("No default assignee found.");
    }
}


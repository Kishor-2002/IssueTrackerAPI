using IssueTrackerAPI.DTOs;
using IssueTrackerAPI.Models;

namespace IssueTrackerAPI.Services;

public interface ITicketService
{
    Task<Ticket> CreateAsync(TicketCreateDTO dto, CancellationToken ct = default);
    Task<List<TicketResponseDTO>> GetAllAsync(CancellationToken ct = default);
    Task<TicketResponseDTO?> GetByIdAsync(int id, CancellationToken ct = default);
    Task<Ticket?> UpdateAsync(int id, TicketDTO dto, CancellationToken ct = default);
    Task<Ticket?> UpdateStatusAsync(int id, UpdateStatusDTO dto, CancellationToken ct = default);
    Task<List<Ticket>> GetAssignedToEmailAsync(string email, CancellationToken ct = default);
    Task<Ticket?> AddCommentAsync(int ticketId, string authorName, CommentCreateDTO dto, CancellationToken ct = default);
    Task<List<TicketComment>> GetCommentsAsync(int ticketId, CancellationToken ct = default);
    Task<bool> DeleteAsync(int id, CancellationToken ct = default);
    Task<List<Ticket>> FilterAsync(string? status, int? assignedTo, int? projectId, CancellationToken ct = default);
}


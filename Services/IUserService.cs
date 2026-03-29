namespace IssueTrackerAPI.Services;

public interface IUserService
{
    Task<List<object>> GetUsersAsync(CancellationToken ct = default);
    Task<object?> GetFirstTicketByUserAsync(int userId, CancellationToken ct = default);
}


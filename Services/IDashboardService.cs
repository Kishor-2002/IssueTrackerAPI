namespace IssueTrackerAPI.Services;

public interface IDashboardService
{
    Task<List<object>> AssignedTicketsAsync(string userEmail, CancellationToken ct = default);
    Task<int> TotalTicketsAsync(CancellationToken ct = default);
    Task<int> TotalOpenTicketsAsync(CancellationToken ct = default);
    Task<int> TotalClosedTicketsAsync(CancellationToken ct = default);
    Task<int> TotalProjectsAsync(CancellationToken ct = default);
}


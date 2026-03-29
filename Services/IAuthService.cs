using IssueTrackerAPI.DTOs;

namespace IssueTrackerAPI.Services;

public interface IAuthService
{
    Task RegisterAsync(UserDTO request, CancellationToken ct = default);
    Task<string> LoginAsync(LoginDTO request, CancellationToken ct = default);
}


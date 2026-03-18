using IssueTrackerAPI.Models;

namespace IssueTrackerAPI.DTOs
{
    public class TicketCreateDTO
    {
        public string Title { get; set; } = string.Empty;
        public int ProjectId { get; set; }
        public int? AssignedToId { get; set; }
        public string Description { get; set; } = string.Empty;
    }
}

using IssueTrackerAPI.Models;

namespace IssueTrackerAPI.DTOs
{
    public class TicketDTO
    {
        public int Id { get; set; }
        public string Title { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;
        public string Status { get; set; } = "ToDo";
        public User? AssignedTo { get; set; }
        public int AssignedToId { get; set; }
        public Project? Project { get; set; }
        public int ProjectId { get; set; }
    }
}

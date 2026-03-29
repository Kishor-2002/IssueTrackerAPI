namespace IssueTrackerAPI.DTOs
{
    public class TicketResponseDTO
    {
        public int Id { get; set; }
        public string Title { get; set; } = string.Empty;
        public string Status { get; set; } = string.Empty;
        public string ProjectName { get; set; } = string.Empty;
        public string AssignedToEmail { get; set; } = string.Empty;
    }
}

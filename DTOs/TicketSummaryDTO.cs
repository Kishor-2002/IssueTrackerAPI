namespace IssueTrackerAPI.DTOs
{
    public class TicketSummaryDTO
    {
        public int Id { get; set; }
        public string Title { get; set; } = string.Empty;
        public string Status { get; set; } = string.Empty;
    }
}
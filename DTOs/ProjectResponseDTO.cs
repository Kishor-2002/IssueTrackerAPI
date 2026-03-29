namespace IssueTrackerAPI.DTOs
{
    public class ProjectResponseDTO
    {
        public int Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;
        public List<TicketSummaryDTO> Tickets { get; set; } = new();
    }
}

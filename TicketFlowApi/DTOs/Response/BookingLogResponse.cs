namespace TicketFlowApi.DTOs.Response;

public class BookingLogResponse
{
    public int Id { get; set; }
    public int EventId { get; set; }
    public int? TicketId { get; set; }
    public int PerformedByUserId { get; set; }
    public string ActionType { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public DateTime Timestamp { get; set; }
}
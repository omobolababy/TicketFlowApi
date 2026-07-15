using TicketFlowApi.Model.Enums;

namespace TicketFlowApi.Model;

public class BookingLog
{
    public int Id { get; set; }
    public int EventId { get; set; }
    public int? TicketId { get; set; }
    public int PerformedByUserId { get; set; }
    public BookingActionType ActionType { get; set; }
    public string Description { get; set; } = string.Empty;
    public DateTime Timestamp { get; set; } = DateTime.Now;

    public Event Event { get; set; } = null!;
}
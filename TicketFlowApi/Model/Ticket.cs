using TicketFlowApi.Model.Enums;

namespace TicketFlowApi.Model;

public class Ticket
{
    public int Id { get; set; }
    public int EventId { get; set; }
    public int UserId { get; set; }
    public TicketStatus Status { get; set; } = TicketStatus.Active;
    public DateTime PurchaseDate { get; set; } = DateTime.Now;

    public Event Event { get; set; } = null!;
    public User User { get; set; } = null!;
}
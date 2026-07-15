namespace TicketFlowApi.DTOs.Request;

public class CancelTicketRequest
{
    public int TicketId { get; set; }
    public int UserId { get; set; }
}
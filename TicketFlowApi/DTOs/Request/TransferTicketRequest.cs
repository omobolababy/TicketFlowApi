namespace TicketFlowApi.DTOs.Request;

public class TransferTicketRequest
{
    public int TicketId { get; set; }
    public int FromUserId { get; set; }
    public string ToUserEmail { get; set; } = string.Empty;
}
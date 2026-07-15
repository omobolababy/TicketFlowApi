namespace TicketFlowApi.DTOs.Response;

public class UserTicketsResponse
{
    public UserResponse User { get; set; } = null!;
    public IEnumerable<TicketResponse> Tickets { get; set; } = new List<TicketResponse>();
}
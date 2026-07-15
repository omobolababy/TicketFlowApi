namespace TicketFlowApi.DTOs.Request;

public class CreateEventRequest
{
    public string Name { get; set; } = string.Empty;
    public DateTime Date { get; set; }
    public int TotalCapacity { get; set; }
    public decimal TicketPrice { get; set; }
    public int OrganizerId { get; set; }
}
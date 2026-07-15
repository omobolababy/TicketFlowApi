using TicketFlowApi.Model.Enums;

namespace TicketFlowApi.Model;

public class User
{
    public int Id { get; set; }
    public string FirstName { get; set; } = string.Empty;
    public string LastName { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public string PhoneNumber { get; set; } = string.Empty;
    public UserRole Role { get; set; }

    public ICollection<Ticket> Tickets { get; set; } = new List<Ticket>();
}
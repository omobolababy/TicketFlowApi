namespace TicketFlowApi.Model;

public class Event
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public DateTime Date { get; set; }
    public int TotalCapacity { get; set; }
    public int AvailableSeats { get; set; }
    public decimal TicketPrice { get; set; }
    public int? OrganizerId { get; set; }

    public User? Organizer { get; set; }
    public ICollection<Ticket> Tickets { get; set; } = new List<Ticket>();
}
using TicketFlowApi.Model;
using TicketFlowApi.Model.Enums;

namespace TicketFlowApi.Repository.Interface;

public interface ITicketRepository
{
    Task<Ticket?> GetByIdAsync(int id);
    Task AddRangeAsync(IEnumerable<Ticket> tickets);
    Task UpdateAsync(Ticket ticket);
    Task<List<Ticket>> GetTicketsByEventAsync(int eventId);

    Task<List<Ticket>> GetTicketsByEventAndStatusAsync(int eventId, TicketStatus status);
}
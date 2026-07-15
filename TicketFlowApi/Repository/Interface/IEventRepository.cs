using TicketFlowApi.Model;

namespace TicketFlowApi.Repository.Interface;

public interface IEventRepository
{
    Task<Event?> GetByIdAsync(int id);
    Task<Event> AddAsync(Event ev);
    Task<List<Event>> GetAvailableEventsAsync();
    Task UpdateAsync(Event ev);
    Task<List<Event>> GetAllEventsAsync();
}
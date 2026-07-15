using Microsoft.EntityFrameworkCore;
using TicketFlowApi.Data;
using TicketFlowApi.Model;
using TicketFlowApi.Repository.Interface;

namespace TicketFlowApi.Repository.Implementation;

public class EventRepository : IEventRepository
{
    private readonly AppDbContext _context;

    public EventRepository(AppDbContext context)
    {
        _context = context;
    }

    public async Task<Event?> GetByIdAsync(int id)
    {
        return await _context.Events.FirstOrDefaultAsync(e => e.Id == id);
    }

    public async Task<Event> AddAsync(Event ev)
    {
        _context.Events.Add(ev);
        await _context.SaveChangesAsync();
        return ev;
    }

    public async Task<List<Event>> GetAvailableEventsAsync()
    {
        var now = DateTime.Now;
        return await _context.Events
            .Where(e => e.AvailableSeats > 0 && e.Date >= now)
            .OrderBy(e => e.Date)
            .ToListAsync();
    }

    public async Task UpdateAsync(Event ev)
    {
        _context.Events.Update(ev);
        await _context.SaveChangesAsync();
    }

    public async Task<List<Event>> GetAllEventsAsync()
    {
        var events = await _context.Events.ToListAsync();
        return events;
    }
}
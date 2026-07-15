using Microsoft.EntityFrameworkCore;
using TicketFlowApi.Data;
using TicketFlowApi.Model;
using TicketFlowApi.Model.Enums;
using TicketFlowApi.Repository.Interface;

namespace TicketFlowApi.Repository.Implementation;

public class TicketRepository : ITicketRepository
{
    private readonly AppDbContext _context;

    public TicketRepository(AppDbContext context)
    {
        _context = context;
    }

    public async Task<Ticket?> GetByIdAsync(int id)
    {
        return await _context.Tickets
            .Include(t => t.Event)
            .Include(t => t.User)
            .FirstOrDefaultAsync(t => t.Id == id);
    }

    public async Task AddRangeAsync(IEnumerable<Ticket> tickets)
    {
        await _context.Tickets.AddRangeAsync(tickets);
        await _context.SaveChangesAsync();
    }

    public async Task UpdateAsync(Ticket ticket)
    {
        _context.Tickets.Update(ticket);
        await _context.SaveChangesAsync();
    }
    
    public async Task<List<Ticket>> GetTicketsByEventAsync(int eventId)
    {
        return await _context.Tickets
            .Include(t => t.User)
            .Include(t => t.Event)
            .Where(t => t.EventId == eventId)
            .ToListAsync();
    }

    public async Task<List<Ticket>> GetTicketsByEventAndStatusAsync(int eventId, TicketStatus status)
    {
        return await _context.Tickets
            .Include(t => t.User)
            .Include(t => t.Event)
            .Where(t => t.EventId == eventId && t.Status == status)
            .ToListAsync();
    }
    
}
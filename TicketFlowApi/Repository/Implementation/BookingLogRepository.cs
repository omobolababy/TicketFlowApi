using Microsoft.EntityFrameworkCore;
using TicketFlowApi.Data;
using TicketFlowApi.Model;
using TicketFlowApi.Repository.Interface;

namespace TicketFlowApi.Repository.Implementation;

public class BookingLogRepository : IBookingLogRepository
{
    private readonly AppDbContext _context;

    public BookingLogRepository(AppDbContext context)
    {
        _context = context;
    }

    public async Task AddAsync(BookingLog log)
    {
        _context.BookingLogs.Add(log);
        await _context.SaveChangesAsync();
    }

    public async Task<List<BookingLog>> GetByEventIdAsync(int eventId)
    {
        return await _context.BookingLogs
            .Where(b => b.EventId == eventId)
            .OrderBy(b => b.Timestamp)
            .ToListAsync();
    }
}
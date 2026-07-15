using TicketFlowApi.Model;

namespace TicketFlowApi.Repository.Interface;

public interface IBookingLogRepository
{
    Task AddAsync(BookingLog log); 
    Task<List<BookingLog>> GetByEventIdAsync(int eventId);
}
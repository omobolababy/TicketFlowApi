using TicketFlowApi.DTOs.Request;
using TicketFlowApi.DTOs.Response;

namespace TicketFlowApi.Services.Interface;

public interface IEventService
{
    Task<ApiResponse<EventResponse>> CreateEventAsync(CreateEventRequest request);
    Task<ApiResponse<IEnumerable<EventResponse>>> GetAvailableEventsAsync();
    // Returns every event in the system
    Task<ApiResponse<IEnumerable<EventResponse>>> GetAllEventsAsync();

    // Returns a single event by its Id
    Task<ApiResponse<EventResponse>> GetEventByIdAsync(int eventId);
    Task<ApiResponse<IEnumerable<BookingLogResponse>>> GetAuditLogAsync(int eventId);
}
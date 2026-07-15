using TicketFlowApi.DTOs.Request;
using TicketFlowApi.DTOs.Response;
using TicketFlowApi.Model.Enums;

namespace TicketFlowApi.Services.Interface;

public interface ITicketService
{
    Task<ApiResponse<IEnumerable<TicketResponse>>> BookTicketsAsync(BookTicketRequest request);
    Task<ApiResponse<TicketResponse>> TransferTicketAsync(TransferTicketRequest request);
    Task<ApiResponse<TicketResponse>> CancelTicketAsync(CancelTicketRequest request);
    Task<ApiResponse<IEnumerable<TicketResponse>>> GetEventTicketsAsync(int eventId);

    Task<ApiResponse<IEnumerable<TicketResponse>>> GetEventTicketsByStatusAsync(
        int eventId,
        TicketStatus status);
}
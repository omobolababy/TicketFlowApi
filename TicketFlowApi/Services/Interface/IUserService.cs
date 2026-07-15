using TicketFlowApi.DTOs.Request;
using TicketFlowApi.DTOs.Response;
using TicketFlowApi.Model.Enums;

namespace TicketFlowApi.Services.Interface;

public interface IUserService
{
    Task<ApiResponse<UserResponse>> RegisterAsync(RegisterUserRequest request);
    Task<ApiResponse<UserTicketsResponse>> GetUserWithTicketsAsync(int userId);
    Task<ApiResponse<IEnumerable<UserResponse>>> GetUsersByRoleAsync(UserRole role);

    Task<ApiResponse<UserResponse>> GetUserByIdAndRoleAsync(int userId, UserRole role);
}
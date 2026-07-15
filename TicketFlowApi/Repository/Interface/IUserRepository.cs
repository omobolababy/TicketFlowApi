using TicketFlowApi.Model;
using TicketFlowApi.Model.Enums;

namespace TicketFlowApi.Repository.Interface;

public interface IUserRepository
{
    Task<User?> GetByIdAsync(int id);
    Task<User?> GetByEmailAsync(string email);
    Task<bool> EmailExistsAsync(string email);
    Task<User> AddAsync(User user);
    Task<List<Ticket>> GetUserTicketsAsync(int userId);
    Task<List<User>> GetUsersByRoleAsync(UserRole role);

    Task<User?> GetByIdAndRoleAsync(int userId, UserRole role);
}
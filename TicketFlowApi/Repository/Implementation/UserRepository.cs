using Microsoft.EntityFrameworkCore;
using TicketFlowApi.Data;
using TicketFlowApi.Model;
using TicketFlowApi.Model.Enums;
using TicketFlowApi.Repository.Interface;

namespace TicketFlowApi.Repository.Implementation;

public class UserRepository : IUserRepository
{
    private readonly AppDbContext _context;

    public UserRepository(AppDbContext context)
    {
        _context = context;
    }

    public async Task<User?> GetByIdAsync(int id)
    {
        return await _context.Users.FirstOrDefaultAsync(u => u.Id == id);
    }

    public async Task<User?> GetByEmailAsync(string email)
    {
        return await _context.Users.FirstOrDefaultAsync(u => u.Email == email);
    }

    public async Task<bool> EmailExistsAsync(string email)
    {
        return await _context.Users.AnyAsync(u => u.Email == email);
    }

    public async Task<User> AddAsync(User user)
    {
        _context.Users.Add(user);
        await _context.SaveChangesAsync();
        return user;
    }

    public async Task<List<Ticket>> GetUserTicketsAsync(int userId)
    {
        return await _context.Tickets
            .Include(t => t.Event)
            .Where(t => t.UserId == userId && t.Status == TicketStatus.Active)
            .ToListAsync();
    }
    
    public async Task<List<User>> GetUsersByRoleAsync(UserRole role)
    {
        return await _context.Users
            .Where(u => u.Role == role)
            .ToListAsync();
    }

    public async Task<User?> GetByIdAndRoleAsync(int userId, UserRole role)
    {
        return await _context.Users
            .FirstOrDefaultAsync(u => u.Id == userId && u.Role == role);
    }
}
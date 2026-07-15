using TicketFlow.Utilities;
using TicketFlowApi.DTOs.Request;
using TicketFlowApi.DTOs.Response;
using TicketFlowApi.Model;
using TicketFlowApi.Model.Enums;
using TicketFlowApi.Repository.Interface;
using TicketFlowApi.Services.Interface;

namespace TicketFlow.Services;

public class UserService : IUserService
{
    private readonly IUserRepository _userRepository;
    private readonly IEmailService _emailService;
    private readonly ISmsService _smsService;
    private readonly ILogger<UserService> _logger;

    public UserService(
        IUserRepository userRepository,
        IEmailService emailService,
        ISmsService smsService,
        ILogger<UserService> logger)
    {
        _userRepository = userRepository;
        _emailService = emailService;
        _smsService = smsService;
        _logger = logger;
    }

    public async Task<ApiResponse<UserResponse>> RegisterAsync(RegisterUserRequest request)
    {
        if (await _userRepository.EmailExistsAsync(request.Email))
        {
            _logger.LogError("Registeration rejected -> email {Email} already exists", request.Email);
            return ApiResponse<UserResponse>.FailureResponse("A user with this email already exists.");
        }

        var user = new User
        {
            FirstName = request.FirstName,
            LastName = request.LastName,
            Email = request.Email,
            PhoneNumber = request.PhoneNumber,
            Role = request.Role
        };

        var created = await _userRepository.AddAsync(user);
        
        //email
        await _emailService.SendWelcomeEmailAsync(
            created.Email,
            $"{created.FirstName} {created.LastName}",
            created.Role.ToString());

        //sms
        await _smsService.SendSmsAsync(
            created.PhoneNumber,
            SmsUtils.GetUserRegistrationSms(created.FirstName, created.LastName));

        var response = new UserResponse
        {
            Id = created.Id,
            FirstName = created.FirstName,
            LastName = created.LastName,
            Email = created.Email,
            PhoneNumber = created.PhoneNumber,
            Role = created.Role
        };

        return ApiResponse<UserResponse>.SuccessResponse(response, "User registered successfully.");
    }

    public async Task<ApiResponse<UserTicketsResponse>> GetUserWithTicketsAsync(int userId)
    {
        var user = await _userRepository.GetByIdAsync(userId);
        if (user is null)
        {
            return ApiResponse<UserTicketsResponse>.FailureResponse("User not found.");
        }

        var tickets = await _userRepository.GetUserTicketsAsync(userId);
        _logger.LogInformation("User {UserId} has {Count} active ticket(s)", userId, tickets.Count);

        var response = new UserTicketsResponse
        {
            User = new UserResponse
            {
                Id = user.Id,
                FirstName = user.FirstName,
                LastName = user.LastName,
                Email = user.Email,
                PhoneNumber = user.PhoneNumber,
                Role = user.Role
            },
            Tickets = tickets.Select(t => new TicketResponse
            {
                Id = t.Id,
                EventId = t.EventId,
                EventName = t.Event.Name,
                UserId = t.UserId,
                Status = t.Status.ToString(),
                PurchaseDate = t.PurchaseDate
            })
        };

        return ApiResponse<UserTicketsResponse>.SuccessResponse(response);
    }
    
    public async Task<ApiResponse<IEnumerable<UserResponse>>> GetUsersByRoleAsync(UserRole role)
    {
        var users = await _userRepository.GetUsersByRoleAsync(role);

        var response = users.Select(u => new UserResponse
        {
            Id = u.Id,
            FirstName = u.FirstName,
            LastName = u.LastName,
            Email = u.Email,
            PhoneNumber = u.PhoneNumber,
            Role = u.Role
        });

        _logger.LogInformation("{Count} {Role}s retrieved successfully", users.Count, role);
        return ApiResponse<IEnumerable<UserResponse>>.SuccessResponse(response, $"{role}s retrieved successfully.");
    }

    public async Task<ApiResponse<UserResponse>> GetUserByIdAndRoleAsync(int userId, UserRole role)
    {
        var user = await _userRepository.GetByIdAndRoleAsync(userId, role);

        if (user == null)
        {

            return ApiResponse<UserResponse>.FailureResponse("User not found.");
        }

        var response = new UserResponse
        {
            Id = user.Id,
            FirstName = user.FirstName,
            LastName = user.LastName,
            Email = user.Email,
            PhoneNumber = user.PhoneNumber,
            Role = user.Role
        };
        _logger.LogInformation("User {UserId} ({Email}) retrieved successfully", user.Id, user.Email);
        return ApiResponse<UserResponse>.SuccessResponse(response);
    }
}
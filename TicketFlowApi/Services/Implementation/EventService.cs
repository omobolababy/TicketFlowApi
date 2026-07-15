using TicketFlow.Utilities;
using TicketFlowApi.DTOs.Request;
using TicketFlowApi.DTOs.Response;
using TicketFlowApi.Model;
using TicketFlowApi.Model.Enums;
using TicketFlowApi.Repository.Interface;
using TicketFlowApi.Services.Interface;

namespace TicketFlow.Services;

public class EventService : IEventService
{
    private readonly IEventRepository _eventRepository;
    private readonly IUserRepository _userRepository;
    private readonly IBookingLogRepository _bookingLogRepository;
    private readonly IEmailService _emailService;
    private readonly ISmsService _smsService;
    private readonly ILogger<EventService> _logger;

    public EventService(
        IEventRepository eventRepository,
        IUserRepository userRepository,
        IBookingLogRepository bookingLogRepository,
        IEmailService emailService,
        ISmsService smsService,
        ILogger<EventService> logger)
    {
        _eventRepository = eventRepository;
        _userRepository = userRepository;
        _bookingLogRepository = bookingLogRepository;
        _emailService = emailService;
        _smsService = smsService;
        _logger = logger;
    }

    public async Task<ApiResponse<EventResponse>> CreateEventAsync(CreateEventRequest request)
    {
        var organizer = await _userRepository.GetByIdAsync(request.OrganizerId);
        if (organizer is null)
        {
            return ApiResponse<EventResponse>.FailureResponse("Organizer not found.");
        }
        _logger.LogError("CreateEvent rejected - Organizer {OrganizerId} not found", request.OrganizerId);

        if (organizer.Role != UserRole.Organizer)
        {
            return ApiResponse<EventResponse>.FailureResponse("Only users with the Organizer role can create events.");
        }
        _logger.LogError("User {UserId} is not an Organizer", organizer.Id);

        if (request.TotalCapacity <= 0)
        {
            return ApiResponse<EventResponse>.FailureResponse("Total capacity must be greater than zero.");
        }
        _logger.LogError(" invalid TotalCapacity {TotalCapacity}", request.TotalCapacity);

        var newEvent = new Event
        {
            Name = request.Name,
            Date = request.Date,
            TotalCapacity = request.TotalCapacity,
            AvailableSeats = request.TotalCapacity,
            TicketPrice = request.TicketPrice,
            OrganizerId = request.OrganizerId
        };

        var created = await _eventRepository.AddAsync(newEvent);
        _logger.LogInformation("CreateEvent -> created Event {EventId} ({Name}), capacity {Capacity}",
            created.Id, created.Name, created.TotalCapacity);

        //email
        await _emailService.SendEventCreatedEmailAsync(
            organizer.Email, $"{organizer.FirstName} {organizer.LastName}", created.Name, created.Date,
            created.TotalCapacity, created.TicketPrice);

        //sms
        await _smsService.SendSmsAsync(
            organizer.PhoneNumber,
            SmsUtils.GetEventCreationSms(
                $"{organizer.FirstName} {organizer.LastName}",
                created.Name,
                created.Date));

        var response = new EventResponse
        {
            Id = created.Id,
            Name = created.Name,
            Date = created.Date,
            TotalCapacity = created.TotalCapacity,
            AvailableSeats = created.AvailableSeats,
            TicketPrice = created.TicketPrice
        };

        return ApiResponse<EventResponse>.SuccessResponse(response, "Event created successfully.");
    }

    public async Task<ApiResponse<IEnumerable<EventResponse>>> GetAvailableEventsAsync()
    {
        var events = await _eventRepository.GetAvailableEventsAsync();
        _logger.LogInformation("GetAvailableEvent -> {Count} event(s) available", events.Count);

        var response = events.Select(e => new EventResponse
        {
            Id = e.Id,
            Name = e.Name,
            Date = e.Date,
            TotalCapacity = e.TotalCapacity,
            AvailableSeats = e.AvailableSeats,
            TicketPrice = e.TicketPrice
        });

        return ApiResponse<IEnumerable<EventResponse>>.SuccessResponse(response);
    }
    
    public async Task<ApiResponse<IEnumerable<EventResponse>>> GetAllEventsAsync()
    {
        var events = await _eventRepository.GetAllEventsAsync();

        var response = events.Select(e => new EventResponse
        {
            Id = e.Id,
            Name = e.Name,
            Date = e.Date,
            TicketPrice = e.TicketPrice,
            TotalCapacity = e.TotalCapacity,
            AvailableSeats = e.AvailableSeats
        });

        return ApiResponse<IEnumerable<EventResponse>>.SuccessResponse(response, "Events retrieved successfully.");
    }

    public async Task<ApiResponse<EventResponse>> GetEventByIdAsync(int eventId)
    {
        var eventt = await _eventRepository.GetByIdAsync(eventId);

        if (eventt == null)
        {
            return ApiResponse<EventResponse>.FailureResponse("Event not found.");
        }

        var response = new EventResponse
        {
            Id = eventt.Id,
            Name = eventt.Name,
            Date = eventt.Date,
            TotalCapacity = eventt.TotalCapacity,
            AvailableSeats = eventt.AvailableSeats
        };

        return ApiResponse<EventResponse>.SuccessResponse(response, "Event retrieved successfully.");
    }

    public async Task<ApiResponse<IEnumerable<BookingLogResponse>>> GetAuditLogAsync(int eventId)
    {
        var eventExists = await _eventRepository.GetByIdAsync(eventId);
        if (eventExists is null)
        {
            return ApiResponse<IEnumerable<BookingLogResponse>>.FailureResponse("Event not found.");
        }
        _logger.LogError("Event {EventId} not found", eventId);

        var logs = await _bookingLogRepository.GetByEventIdAsync(eventId);
        _logger.LogInformation("GetAuditLog - Event {EventId} has {Count} log entry", eventId, logs.Count);

        var response = logs.Select(l => new BookingLogResponse
        {
            Id = l.Id,
            EventId = l.EventId,
            TicketId = l.TicketId,
            PerformedByUserId = l.PerformedByUserId,
            ActionType = l.ActionType.ToString(),
            Description = l.Description,
            Timestamp = l.Timestamp
        });

        return ApiResponse<IEnumerable<BookingLogResponse>>.SuccessResponse(response);
    }
}
using TicketFlow.Utilities;
using TicketFlowApi.DTOs.Request;
using TicketFlowApi.DTOs.Response;
using TicketFlowApi.Model;
using TicketFlowApi.Model.Enums;
using TicketFlowApi.Repository.Interface;
using TicketFlowApi.Services.Interface;

namespace TicketFlow.Services;

// Core ticketing logic: booking, transferring, and cancelling tickets.
// Every mutating action here writes a BookingLog entry and fires notifications.
public class TicketService : ITicketService
{
    private readonly ITicketRepository _ticketRepository;
    private readonly IEventRepository _eventRepository;
    private readonly IUserRepository _userRepository;
    private readonly IBookingLogRepository _bookingLogRepository;
    private readonly IEmailService _emailService;
    private readonly ISmsService _smsService;
    private readonly ILogger<TicketService> _logger;

    public TicketService(
        ITicketRepository ticketRepository,
        IEventRepository eventRepository,
        IUserRepository userRepository,
        IBookingLogRepository bookingLogRepository,
        IEmailService emailService,
        ISmsService smsService,
        ILogger<TicketService> logger)
    {
        _ticketRepository = ticketRepository;
        _eventRepository = eventRepository;
        _userRepository = userRepository;
        _bookingLogRepository = bookingLogRepository;
        _emailService = emailService;
        _smsService = smsService;
        _logger = logger;
    }

    public async Task<ApiResponse<IEnumerable<TicketResponse>>> BookTicketsAsync(BookTicketRequest request)
    {
        if (request.Quantity <= 0)
        {
            return ApiResponse<IEnumerable<TicketResponse>>.FailureResponse("Quantity must be greater than zero.");
        }

        var user = await _userRepository.GetByIdAsync(request.UserId);
        if (user is null)
        {
            return ApiResponse<IEnumerable<TicketResponse>>.FailureResponse("User not found.");
        }

        if (user.Role != UserRole.Attendee && user.Role != UserRole.Organizer)
        {
            return ApiResponse<IEnumerable<TicketResponse>>.FailureResponse("Only Attendees and Organizers can book tickets.");
        }

        _logger.LogError("BookTickets rejected {UserId} has invalid role {Role}", user.Id, user.Role);
        
        var ev = await _eventRepository.GetByIdAsync(request.EventId);
        if (ev is null)
        {
            return ApiResponse<IEnumerable<TicketResponse>>.FailureResponse("Event not found.");
        }

        _logger.LogError("BookTickets rejected - Event {EventId} not found", request.EventId);
        
        if (ev.AvailableSeats < request.Quantity)
        {
            return ApiResponse<IEnumerable<TicketResponse>>.FailureResponse("Not enough seats available.");
        }

        _logger.LogError("BookTickets rejected - Event {EventId} has {AvailableSeats} seat(s), requested {Quantity}",
            ev.Id, ev.AvailableSeats, request.Quantity);
        
        var tickets = new List<Ticket>();
        for (int i = 0; i < request.Quantity; i++)
        {
            tickets.Add(new Ticket
            {
                EventId = ev.Id,
                UserId = user.Id,
                Status = TicketStatus.Active,
                PurchaseDate = DateTime.Now
            });
        }

        await _ticketRepository.AddRangeAsync(tickets);
        ev.AvailableSeats -= request.Quantity;
        await _eventRepository.UpdateAsync(ev);
        _logger.LogInformation("BookTickets - Event {EventId} now has {AvailableSeats} seat(s) left",
            ev.Id, ev.AvailableSeats);

        await _bookingLogRepository.AddAsync(new BookingLog
        {
            EventId = ev.Id,
            PerformedByUserId = user.Id,
            ActionType = BookingActionType.Purchase,
            Description = $"{user.FirstName} {user.LastName} booked {request.Quantity} ticket(s) for '{ev.Name}'."
        });

        var reference = $"BK-{Guid.NewGuid():N}"[..12].ToUpperInvariant();

        //email
        await _emailService.SendBookingConfirmationEmailAsync(
            user.Email, $"{user.FirstName} {user.LastName}", ev.Name, ev.Date,
            request.Quantity, ev.TicketPrice * request.Quantity, reference);

        //sms
        await _smsService.SendSmsAsync(
            user.PhoneNumber,
            SmsUtils.GetTicketBookingSms(
                $"{user.FirstName} {user.LastName}",
                ev.Name,
                request.Quantity,
                reference));
        

        var response = tickets.Select(t => new TicketResponse
        {
            Id = t.Id,
            EventId = t.EventId,
            EventName = ev.Name,
            UserId = t.UserId,
            Status = t.Status.ToString(),
            PurchaseDate = t.PurchaseDate
        });

        return ApiResponse<IEnumerable<TicketResponse>>.SuccessResponse(response, "Tickets booked successfully.");
    }

    public async Task<ApiResponse<TicketResponse>> TransferTicketAsync(TransferTicketRequest request)
    {
        var ticket = await _ticketRepository.GetByIdAsync(request.TicketId);
        if (ticket is null)
        {
            return ApiResponse<TicketResponse>.FailureResponse("Ticket not found.");
        }

        _logger.LogError("TransferTicket rejected - Ticket {TicketId} not found", request.TicketId);
        
        if (ticket.UserId != request.FromUserId)
        {
            return ApiResponse<TicketResponse>.FailureResponse("You do not own this ticket.");
        }
        
        _logger.LogError("TransferTicket rejected - User {UserId} does not own Ticket {TicketId}",
            request.FromUserId, ticket.Id);

        var sender = await _userRepository.GetByIdAsync(request.FromUserId);
        if (sender is null)
        {
            return ApiResponse<TicketResponse>.FailureResponse("Sender not found.");
        }
        _logger.LogError("TransferTicket rejected - Sender {UserId} not found", request.FromUserId);

        if (sender.Role != UserRole.Attendee && sender.Role != UserRole.Organizer)
        {
            return ApiResponse<TicketResponse>.FailureResponse("Only Attendees and Organizers can transfer tickets.");
        }

        if (ticket.Status != TicketStatus.Active)
        {
            return ApiResponse<TicketResponse>.FailureResponse("Only active tickets can be transferred.");
        }

        var newOwner = await _userRepository.GetByEmailAsync(request.ToUserEmail);
        if (newOwner is null)
        {
            return ApiResponse<TicketResponse>.FailureResponse("Recipient user not found.");
        }
        _logger.LogError("TransferTicket rejected - recipient {Email} not found", request.ToUserEmail);

        var previousOwnerId = ticket.UserId;
        ticket.UserId = newOwner.Id;
        ticket.Status = TicketStatus.Transferred;
        
        await _ticketRepository.UpdateAsync(ticket);
        _logger.LogInformation("TransferTicket - Ticket {TicketId} moved from User {FromUserId} to User {ToUserId}",
            ticket.Id, previousOwnerId, newOwner.Id);

        await _bookingLogRepository.AddAsync(new BookingLog
        {
            EventId = ticket.EventId,
            TicketId = ticket.Id,
            PerformedByUserId = previousOwnerId,
            ActionType = BookingActionType.Transfer,
            Description = $"Ticket #{ticket.Id} transferred from user #{previousOwnerId} to {newOwner.Email}."
        });
        _logger.LogInformation("TransferTicket - booking log written for Ticket {TicketId}", ticket.Id);

        var reference = $"TR-{Guid.NewGuid():N}"[..12].ToUpperInvariant();
        //new owner transfer email
        await _emailService.SendTicketTransferEmailAsync(
            newOwner.Email, $"{newOwner.FirstName} {newOwner.LastName}", ticket.Event.Name, ticket.Event.Date,
            ticket.Id, reference);
        
        //sms to new owner
        await _smsService.SendSmsAsync(
            newOwner.PhoneNumber,
            SmsUtils.GetTicketTransferSms(
                $"{newOwner.FirstName} {newOwner.LastName}",
                ticket.Event.Name, $"{newOwner.FirstName} {newOwner.LastName}", ticket.Id,
                reference));
        
        //previous owner gets confirmation email
        var previousOwner = await _userRepository.GetByIdAsync(previousOwnerId);
        if (previousOwner != null)
        {
            await _emailService.SendTicketTransferEmailAsync(
                previousOwner.Email, $"{previousOwner.FirstName} {previousOwner.LastName}", ticket.Event.Name, ticket.Event.Date,
                ticket.Id, reference);
            //sms sent to previous owner
            await _smsService.SendSmsAsync(
                previousOwner.PhoneNumber,
                SmsUtils.GetTicketTransferConfirmationSms(
                    $"{previousOwner.FirstName} {previousOwner.LastName}",
                    $"{newOwner.FirstName} {newOwner.LastName}",
                    ticket.Event.Name,
                    reference));
        }

        _logger.LogInformation("TransferTicket - transfer email sent to {Email} (Ref: {Reference})", newOwner.Email, reference);

        var response = new TicketResponse
        {
            Id = ticket.Id,
            EventId = ticket.EventId,
            EventName = ticket.Event.Name,
            UserId = ticket.UserId,
            Status = ticket.Status.ToString(),
            PurchaseDate = ticket.PurchaseDate
        };

        return ApiResponse<TicketResponse>.SuccessResponse(response, "Ticket transferred successfully.");
    }

    public async Task<ApiResponse<TicketResponse>> CancelTicketAsync(CancelTicketRequest request)
    {
        var ticket = await _ticketRepository.GetByIdAsync(request.TicketId);
        if (ticket is null)
        {
            return ApiResponse<TicketResponse>.FailureResponse("Ticket not found.");
        }
        _logger.LogError("CancelTicket rejected - Ticket {TicketId} not found", request.TicketId);

        if (ticket.UserId != request.UserId)
        {
            return ApiResponse<TicketResponse>.FailureResponse("You do not own this ticket.");
        }
        _logger.LogError("CancelTicket rejected - User {UserId} does not own Ticket {TicketId}",
            request.UserId, ticket.Id);

        var user = await _userRepository.GetByIdAsync(request.UserId);
        if (user is null)
        {
            return ApiResponse<TicketResponse>.FailureResponse("User not found.");
        }
        _logger.LogError("CancelTicket rejected - User {UserId} not found", request.UserId);

        if (user.Role != UserRole.Attendee && user.Role != UserRole.Organizer)
        {
            return ApiResponse<TicketResponse>.FailureResponse("Only Attendees and Organizers can cancel tickets.");
        }
        _logger.LogError("CancelTicket rejected - User {UserId} has invalid role {Role}", user.Id, user.Role);

        if (ticket.Status != TicketStatus.Active)
        {
            return ApiResponse<TicketResponse>.FailureResponse("Ticket is already cancelled.");
        }
        _logger.LogError("CancelTicketAsync rejected -> Ticket {TicketId} already cancelled", ticket.Id);

        ticket.Status = TicketStatus.Cancelled;
        await _ticketRepository.UpdateAsync(ticket);
        _logger.LogInformation("CancelTicketAsync -> Ticket {TicketId} cancelled by User {UserId}", ticket.Id, request.UserId);

        var ev = await _eventRepository.GetByIdAsync(ticket.EventId);
        if (ev is not null)
        {
            ev.AvailableSeats += 1;
            await _eventRepository.UpdateAsync(ev);
            _logger.LogInformation("CancelTicketAsync -> Event {EventId} now has {AvailableSeats} seat(s) left",
                ev.Id, ev.AvailableSeats);
        }

        await _bookingLogRepository.AddAsync(new BookingLog
        {
            EventId = ticket.EventId,
            TicketId = ticket.Id,
            PerformedByUserId = request.UserId,
            ActionType = BookingActionType.Cancellation,
            Description = $"Ticket #{ticket.Id} cancelled by user #{request.UserId}."
        });
        _logger.LogInformation("CancelTicketAsync -> booking log written for Ticket {TicketId}", ticket.Id);

        //email
        var reference = $"CN-{Guid.NewGuid():N}"[..12].ToUpperInvariant();
        await _emailService.SendTicketCancellationEmailAsync(
            ticket.User.Email, $"{ticket.User.FirstName} {ticket.User.LastName}", ticket.Event.Name, ticket.Id, reference);
        //sms
        await _smsService.SendSmsAsync(
            ticket.User.PhoneNumber,
            SmsUtils.GetTicketCancellationSms(
                $"{ticket.User.FirstName} {ticket.User.LastName}",
                ticket.Event.Name, ticket.Id,
                reference));
        _logger.LogInformation("CancelTicketAsync -> cancellation email sent to {Email} (Ref: {Reference})", ticket.User.Email, reference);

        var response = new TicketResponse
        {
            Id = ticket.Id,
            EventId = ticket.EventId,
            EventName = ticket.Event.Name,
            UserId = ticket.UserId,
            Status = ticket.Status.ToString(),
            PurchaseDate = ticket.PurchaseDate
        };

        return ApiResponse<TicketResponse>.SuccessResponse(response, "Ticket cancelled successfully.");
    }
    
    public async Task<ApiResponse<IEnumerable<TicketResponse>>> GetEventTicketsAsync(int eventId)
    {
        var tickets = await _ticketRepository.GetTicketsByEventAsync(eventId);

        var response = tickets.Select(t => new TicketResponse
        {
            Id = t.Id,
            EventId = t.EventId,
            EventName = t.Event.Name,
            UserId = t.UserId,
            UserName = t.User.FirstName + " " + t.User.LastName,
            Status = t.Status.ToString(),
            PurchaseDate = t.PurchaseDate
        });

        return ApiResponse<IEnumerable<TicketResponse>>
            .SuccessResponse(response);
    }
    
    public async Task<ApiResponse<IEnumerable<TicketResponse>>> GetEventTicketsByStatusAsync(
        int eventId,
        TicketStatus status)
    {
        var tickets = await _ticketRepository
            .GetTicketsByEventAndStatusAsync(eventId, status);

        var response = tickets.Select(t => new TicketResponse
        {
            Id = t.Id,
            EventId = t.EventId,
            EventName = t.Event.Name,
            UserId = t.UserId,
            UserName = t.User.FirstName + " " + t.User.LastName,
            Status = t.Status.ToString(),
            PurchaseDate = t.PurchaseDate
        });

        return ApiResponse<IEnumerable<TicketResponse>>
            .SuccessResponse(response);
    }
}
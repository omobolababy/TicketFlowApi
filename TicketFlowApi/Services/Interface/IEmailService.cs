namespace TicketFlowApi.Services.Interface;

public interface IEmailService
{
    Task SendWelcomeEmailAsync(string toEmail, string customerName, string role);
    Task SendBookingConfirmationEmailAsync(string toEmail, string customerName, string eventName,
                                                  DateTime eventDate, int quantity, decimal totalAmount, string reference);
    Task SendTicketCancellationEmailAsync(string toEmail, string customerName, string eventName,
        int ticketId, string reference);
    Task SendTicketTransferEmailAsync(string toEmail, string customerName, string eventName,
        DateTime eventDate, int ticketId, string reference);
    Task SendEventCreatedEmailAsync(string toEmail, string organizerName, string eventName,
        DateTime eventDate, int totalCapacity, decimal ticketPrice);
}
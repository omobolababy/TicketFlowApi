namespace TicketFlowApi.Services.Interface;

public interface ISmsService
{
    Task SendSmsAsync(string recipientNumber, string message);
}
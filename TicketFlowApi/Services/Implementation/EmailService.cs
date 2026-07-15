using MailKit.Net.Smtp;
using Microsoft.Extensions.Options;
using MimeKit;
using MimeKit.Text;
using TicketFlowApi.Services.Interface;
using TicketFlowApi.Utilities;

namespace TicketFlowApi.Services.Implementation;

public class EmailService : IEmailService
{
    private readonly SmtpMail _smtpMail;
    private readonly ILogger<EmailService> _logger;

    public EmailService(IOptions<SmtpMail> smtpMail, ILogger<EmailService> logger)
    {
        _smtpMail = smtpMail.Value;
        _logger = logger;
    }
    
    private async Task SendMimeMessageAsync(MimeMessage message)
    {
        _logger.LogInformation($"Sending Email to {message.To} (Subject: {message.Subject})");

        using var client = new SmtpClient();

        try
        {
            _logger.LogInformation($"Connecting to smtp Server {_smtpMail.Server}:{_smtpMail.Port}");

            await client.ConnectAsync(_smtpMail.Server, _smtpMail.Port, false);
            _logger.LogInformation($"Connected to smtp Server");
            await client.AuthenticateAsync(_smtpMail.Username, _smtpMail.Password);
            _logger.LogInformation($"Authenticated to smtp Server");
            await client.SendAsync(message);
            _logger.LogInformation($"Email sent to {message.To} successfully");

            await client.DisconnectAsync(true);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, $"Error occured while sending email to {message.To}");
        }
    }

    public MimeMessage CreateBaseMessage(string toEmail, string subject)
    {
        var message = new MimeMessage();
        message.From.Add(new MailboxAddress(_smtpMail.SenderName, _smtpMail.SenderEmail));
        message.To.Add(new MailboxAddress(toEmail, toEmail));
        message.Subject = subject;
        return message;
    }

    public async Task SendBookingConfirmationEmailAsync(string toEmail, string customerName, string eventName,
        DateTime eventDate, int quantity, decimal totalAmount, string reference)
    {
        var subject = "Booking Confirmed";
        var htmlBody = MailUtils.GetBookingConfirmationEmailHtml(customerName, eventName, eventDate, quantity, totalAmount, reference);
        var message = CreateBaseMessage(toEmail, subject);
        message.Body = new TextPart(TextFormat.Html) { Text = htmlBody };
        await SendMimeMessageAsync(message);
    }

    public async Task SendTicketTransferEmailAsync(string toEmail, string customerName, string eventName,
        DateTime eventDate, int ticketId, string reference)
    {
        var subject = "You've Received a Ticket!";
        var htmlBody = MailUtils.GetTicketTransferEmailHtml(customerName, eventName, eventDate, ticketId, reference);
        var message = CreateBaseMessage(toEmail, subject);
        message.Body = new TextPart(TextFormat.Html) { Text = htmlBody };
        await SendMimeMessageAsync(message);
    }

    public async Task SendTicketCancellationEmailAsync(string toEmail, string customerName, string eventName,
        int ticketId, string reference)
    {
        var subject = "Ticket Cancelled";
        var htmlBody = MailUtils.GetTicketCancellationEmailHtml(customerName, eventName, ticketId, reference);
        var message = CreateBaseMessage(toEmail, subject);
        message.Body = new TextPart(TextFormat.Html) { Text = htmlBody };
        await SendMimeMessageAsync(message);
    }
    
    public async Task SendWelcomeEmailAsync(string toEmail, string customerName, string role)
    {
        var subject = "Welcome to TicketFlow!";
        var htmlBody = MailUtils.GetWelcomeEmailHtml(customerName, role);
        var message = CreateBaseMessage(toEmail, subject);
        message.Body = new TextPart(TextFormat.Html) { Text = htmlBody };
        await SendMimeMessageAsync(message);
    }

    public async Task SendEventCreatedEmailAsync(string toEmail, string organizerName, string eventName,
        DateTime eventDate, int totalCapacity, decimal ticketPrice)
    {
        var subject = "Your Event Is Live";
        var htmlBody = MailUtils.GetEventCreatedEmailHtml(organizerName, eventName, eventDate, totalCapacity, ticketPrice);
        var message = CreateBaseMessage(toEmail, subject);
        message.Body = new TextPart(TextFormat.Html) { Text = htmlBody };
        await SendMimeMessageAsync(message);
    }
}
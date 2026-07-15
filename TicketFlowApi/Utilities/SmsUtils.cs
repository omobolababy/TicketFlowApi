namespace TicketFlow.Utilities;

public static class SmsUtils
{
    public static string GetUserRegistrationSms(string FirstName, string LastName)
    {
        return $"Welcome {FirstName} {LastName}! Your TicketFlow account has been created successfully. You can now discover events and book tickets.";
    }

    public static string GetEventCreationSms(string organizerName, string eventTitle, DateTime eventDate)
    {
        return $"Hello {organizerName}! Your event \"{eventTitle}\" has been created successfully and is scheduled for {eventDate:dd MMM yyyy h:mm tt}.";
    }

    public static string GetTicketBookingSms(
        string attendeeName,
        string eventTitle,
        int quantity,
        string reference)
    {
        return $"Hi {attendeeName}! Your booking for {quantity} ticket(s) to \"{eventTitle}\" was successful. Ref: {reference}.";
    }
    public static string GetTicketTransferSms(string receiverName, string eventTitle, string ticketNumber , int quantity, string reference)
    {
        return $"Hi {receiverName}! A ticket for \"{eventTitle}\" has been transferred to you successfully. Ticket No: {ticketNumber},  Quantity: {quantity}, Reference: {reference}.";
    }

    public static string GetTicketTransferConfirmationSms(string senderName, string receiverName, string eventTitle, string ticketNumber)
    {
        return $"Hello {senderName}! You have successfully transferred your ticket for \"{eventTitle}\" to {receiverName}. Ticket No: {ticketNumber}.";
    }

    public static string GetTicketCancellationSms(string attendeeName, string eventTitle, int ticketId, string reference)
    {
        return $"Hello {attendeeName}! Your ticket for \"{eventTitle}\" (Ticket No: {ticketId}) has been cancelled successfully, Reference{reference}.";
    }
}
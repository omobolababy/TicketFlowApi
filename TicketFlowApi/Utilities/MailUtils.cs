namespace TicketFlowApi.Utilities;

public class MailUtils
{
    // Shared helper to format currency in Naira
    private static string FormatNaira(decimal amount) => $"{amount:N2} ₦";

    // ------------------------------------------------
    // 1. Welcome Email
    // ------------------------------------------------
    public static string GetWelcomeEmailHtml(string customerName, string role)
    {
        string roleDisplay = role == "Organizer" ? "an Organizer" : "a " + role;
        string actionText = role == "Organizer"
            ? "start creating events for attendees to book."
            : "browse available events and book your first ticket.";

        return $@"
        <!DOCTYPE html>
        <html>
        <head><meta charset='UTF-8'></head>
        <body style='margin:0; padding:0; background:#f4f7fc; font-family: 'Segoe UI', Arial, sans-serif;'>
            <table width='100%' cellpadding='0' cellspacing='0' style='background:#f4f7fc;'>
                <tr><td align='center' style='padding:20px 0;'>
                    <table width='600' cellpadding='0' cellspacing='0' style='background:#ffffff; border-radius:12px; box-shadow:0 4px 12px rgba(0,0,0,0.08); overflow:hidden;'>
                        <tr><td style='background:linear-gradient(135deg, #6C63FF, #3F3D9E); padding:30px 40px; text-align:center;'>
                            <h1 style='margin:0; color:#ffffff; font-size:28px; font-weight:600; letter-spacing:1px;'>🎟️ TicketFlow</h1>
                            <p style='margin:8px 0 0; color:rgba(255,255,255,0.8); font-size:16px;'>Welcome aboard!</p>
                        </td></tr>
                        <tr><td style='padding:40px 40px 30px;'>
                            <h2 style='margin:0 0 16px; color:#2c3e50; font-size:24px;'>Hello, {customerName}! 👋</h2>
                            <p style='margin:0 0 20px; color:#555; font-size:16px; line-height:1.6;'>
                                Your account has been created as <strong style='color:#6C63FF;'>{roleDisplay}</strong>.
                            </p>
                            <div style='background:#f0f4ff; border-left:4px solid #6C63FF; padding:16px 20px; border-radius:4px; margin-bottom:24px;'>
                                <p style='margin:0; color:#333; font-size:15px;'>
                                    <strong>You're all set —</strong> {actionText}
                                </p>
                            </div>
                            <p style='margin:0; color:#777; font-size:14px;'>If you have any questions, feel free to reach out.</p>
                        </td></tr>
                        <tr><td style='background:#f8fafc; padding:20px 40px; text-align:center; border-top:1px solid #e9edf2;'>
                            <p style='margin:0; color:#999; font-size:13px;'>© 2026 TicketFlow · All rights reserved.</p>
                        </td></tr>
                    </table>
                </td></tr>
            </table>
        </body>
        </html>";
    }

    // ------------------------------------------------
    // 2. Event Created Email
    // ------------------------------------------------
    public static string GetEventCreatedEmailHtml(string organizerName, string eventName, DateTime eventDate,
        int totalCapacity, decimal ticketPrice)
    {
        string price = FormatNaira(ticketPrice);

        return $@"
        <!DOCTYPE html>
        <html>
        <head><meta charset='UTF-8'></head>
        <body style='margin:0; padding:0; background:#f4f7fc; font-family: 'Segoe UI', Arial, sans-serif;'>
            <table width='100%' cellpadding='0' cellspacing='0' style='background:#f4f7fc;'>
                <tr><td align='center' style='padding:20px 0;'>
                    <table width='600' cellpadding='0' cellspacing='0' style='background:#ffffff; border-radius:12px; box-shadow:0 4px 12px rgba(0,0,0,0.08); overflow:hidden;'>
                        <tr><td style='background:linear-gradient(135deg, #00B894, #00695C); padding:30px 40px; text-align:center;'>
                            <h1 style='margin:0; color:#ffffff; font-size:26px; font-weight:600;'>✅ Event Created</h1>
                            <p style='margin:6px 0 0; color:rgba(255,255,255,0.85); font-size:15px;'>Your event is now live!</p>
                        </td></tr>
                        <tr><td style='padding:40px 40px 30px;'>
                            <p style='margin:0 0 8px; color:#2c3e50; font-size:18px; font-weight:500;'>Hi {organizerName},</p>
                            <p style='margin:0 0 24px; color:#555; font-size:16px; line-height:1.6;'>
                                Your event <strong style='color:#00B894;'>{eventName}</strong> is ready and open for bookings.
                            </p>
                            <table width='100%' cellpadding='0' cellspacing='0' style='background:#f9fbfd; border-radius:8px; border:1px solid #e2e8f0;'>
                                <tr><td style='padding:16px 20px; border-bottom:1px solid #e2e8f0;'>
                                    <table width='100%' cellpadding='0' cellspacing='0'>
                                        <tr><td style='color:#666; font-size:14px;'>📅 Date</td>
                                            <td style='color:#2d3748; font-size:15px; font-weight:500; text-align:right;'>{eventDate:dddd, MMMM d, yyyy h:mm tt}</td>
                                        </tr>
                                    </table>
                                </td></tr>
                                <tr><td style='padding:16px 20px; border-bottom:1px solid #e2e8f0;'>
                                    <table width='100%' cellpadding='0' cellspacing='0'>
                                        <tr><td style='color:#666; font-size:14px;'>👥 Capacity</td>
                                            <td style='color:#2d3748; font-size:15px; font-weight:500; text-align:right;'>{totalCapacity} seats</td>
                                        </tr>
                                    </table>
                                </td></tr>
                                <tr><td style='padding:16px 20px;'>
                                    <table width='100%' cellpadding='0' cellspacing='0'>
                                        <tr><td style='color:#666; font-size:14px;'>💰 Ticket Price</td>
                                            <td style='color:#00B894; font-size:17px; font-weight:600; text-align:right;'>{price}</td>
                                        </tr>
                                    </table>
                                </td></tr>
                            </table>
                            <div style='margin-top:28px; text-align:center;'>
                                <a href='#' style='display:inline-block; background:#00B894; color:#ffffff; padding:12px 32px; border-radius:6px; text-decoration:none; font-weight:500; font-size:15px;'>View Event</a>
                            </div>
                        </td></tr>
                        <tr><td style='background:#f8fafc; padding:20px 40px; text-align:center; border-top:1px solid #e9edf2;'>
                            <p style='margin:0; color:#999; font-size:13px;'>© 2026 TicketFlow · All rights reserved.</p>
                        </td></tr>
                    </table>
                </td></tr>
            </table>
        </body>
        </html>";
    }

    // ------------------------------------------------
    // 3. Booking Confirmation Email
    // ------------------------------------------------
    public static string GetBookingConfirmationEmailHtml(string customerName, string eventName, DateTime eventDate,
        int quantity, decimal totalAmount, string reference)
    {
        string amount = FormatNaira(totalAmount);

        return $@"
        <!DOCTYPE html>
        <html>
        <head><meta charset='UTF-8'></head>
        <body style='margin:0; padding:0; background:#f4f7fc; font-family: 'Segoe UI', Arial, sans-serif;'>
            <table width='100%' cellpadding='0' cellspacing='0' style='background:#f4f7fc;'>
                <tr><td align='center' style='padding:20px 0;'>
                    <table width='600' cellpadding='0' cellspacing='0' style='background:#ffffff; border-radius:12px; box-shadow:0 4px 12px rgba(0,0,0,0.08); overflow:hidden;'>
                        <tr><td style='background:linear-gradient(135deg, #F39C12, #D35400); padding:30px 40px; text-align:center;'>
                            <h1 style='margin:0; color:#ffffff; font-size:26px; font-weight:600;'>🎟️ Booking Confirmed</h1>
                            <p style='margin:6px 0 0; color:rgba(255,255,255,0.85); font-size:15px;'>Your tickets are ready!</p>
                        </td></tr>
                        <tr><td style='padding:40px 40px 30px;'>
                            <p style='margin:0 0 8px; color:#2c3e50; font-size:18px; font-weight:500;'>Hi {customerName},</p>
                            <p style='margin:0 0 24px; color:#555; font-size:16px; line-height:1.6;'>
                                Your booking for <strong style='color:#F39C12;'>{eventName}</strong> has been confirmed.
                            </p>
                            <table width='100%' cellpadding='0' cellspacing='0' style='background:#f9fbfd; border-radius:8px; border:1px solid #e2e8f0;'>
                                <tr><td style='padding:16px 20px; border-bottom:1px solid #e2e8f0;'>
                                    <table width='100%' cellpadding='0' cellspacing='0'>
                                        <tr><td style='color:#666; font-size:14px;'>📅 Event</td>
                                            <td style='color:#2d3748; font-size:15px; font-weight:500; text-align:right;'>{eventName}</td>
                                        </tr>
                                    </table>
                                </td></tr>
                                <tr><td style='padding:16px 20px; border-bottom:1px solid #e2e8f0;'>
                                    <table width='100%' cellpadding='0' cellspacing='0'>
                                        <tr><td style='color:#666; font-size:14px;'>📅 Date</td>
                                            <td style='color:#2d3748; font-size:15px; font-weight:500; text-align:right;'>{eventDate:dddd, MMMM d, yyyy h:mm tt}</td>
                                        </tr>
                                    </table>
                                </td></tr>
                                <tr><td style='padding:16px 20px; border-bottom:1px solid #e2e8f0;'>
                                    <table width='100%' cellpadding='0' cellspacing='0'>
                                        <tr><td style='color:#666; font-size:14px;'>🎫 Tickets</td>
                                            <td style='color:#2d3748; font-size:15px; font-weight:500; text-align:right;'>{quantity}</td>
                                        </tr>
                                    </table>
                                </td></tr>
                                <tr><td style='padding:16px 20px; border-bottom:1px solid #e2e8f0;'>
                                    <table width='100%' cellpadding='0' cellspacing='0'>
                                        <tr><td style='color:#666; font-size:14px;'>💰 Total Paid</td>
                                            <td style='color:#F39C12; font-size:17px; font-weight:600; text-align:right;'>{amount}</td>
                                        </tr>
                                    </table>
                                </td></tr>
                                <tr><td style='padding:16px 20px;'>
                                    <table width='100%' cellpadding='0' cellspacing='0'>
                                        <tr><td style='color:#666; font-size:14px;'>🔖 Reference</td>
                                            <td style='color:#2d3748; font-size:14px; font-weight:500; text-align:right;'>{reference}</td>
                                        </tr>
                                    </table>
                                </td></tr>
                            </table>
                            <p style='margin-top:24px; color:#777; font-size:15px;'>See you there! 🎉</p>
                        </td></tr>
                        <tr><td style='background:#f8fafc; padding:20px 40px; text-align:center; border-top:1px solid #e9edf2;'>
                            <p style='margin:0; color:#999; font-size:13px;'>© 2026 TicketFlow · All rights reserved.</p>
                        </td></tr>
                    </table>
                </td></tr>
            </table>
        </body>
        </html>";
    }

    // ------------------------------------------------
    // 4. Ticket Transfer Email
    // ------------------------------------------------
    public static string GetTicketTransferEmailHtml(string customerName, string eventName, DateTime eventDate,
        int ticketId, string reference)
    {
        return $@"
        <!DOCTYPE html>
        <html>
        <head><meta charset='UTF-8'></head>
        <body style='margin:0; padding:0; background:#f4f7fc; font-family: 'Segoe UI', Arial, sans-serif;'>
            <table width='100%' cellpadding='0' cellspacing='0' style='background:#f4f7fc;'>
                <tr><td align='center' style='padding:20px 0;'>
                    <table width='600' cellpadding='0' cellspacing='0' style='background:#ffffff; border-radius:12px; box-shadow:0 4px 12px rgba(0,0,0,0.08); overflow:hidden;'>
                        <tr><td style='background:linear-gradient(135deg, #3498DB, #2C3E50); padding:30px 40px; text-align:center;'>
                            <h1 style='margin:0; color:#ffffff; font-size:26px; font-weight:600;'>🎁 You've Received a Ticket!</h1>
                            <p style='margin:6px 0 0; color:rgba(255,255,255,0.85); font-size:15px;'>A ticket has been transferred to you</p>
                        </td></tr>
                        <tr><td style='padding:40px 40px 30px;'>
                            <p style='margin:0 0 8px; color:#2c3e50; font-size:18px; font-weight:500;'>Hi {customerName},</p>
                            <p style='margin:0 0 24px; color:#555; font-size:16px; line-height:1.6;'>
                                A ticket for <strong style='color:#3498DB;'>{eventName}</strong> has been transferred to you.
                            </p>
                            <table width='100%' cellpadding='0' cellspacing='0' style='background:#f9fbfd; border-radius:8px; border:1px solid #e2e8f0;'>
                                <tr><td style='padding:16px 20px; border-bottom:1px solid #e2e8f0;'>
                                    <table width='100%' cellpadding='0' cellspacing='0'>
                                        <tr><td style='color:#666; font-size:14px;'>📅 Event</td>
                                            <td style='color:#2d3748; font-size:15px; font-weight:500; text-align:right;'>{eventName}</td>
                                        </tr>
                                    </table>
                                </td></tr>
                                <tr><td style='padding:16px 20px; border-bottom:1px solid #e2e8f0;'>
                                    <table width='100%' cellpadding='0' cellspacing='0'>
                                        <tr><td style='color:#666; font-size:14px;'>📅 Date</td>
                                            <td style='color:#2d3748; font-size:15px; font-weight:500; text-align:right;'>{eventDate:dddd, MMMM d, yyyy h:mm tt}</td>
                                        </tr>
                                    </table>
                                </td></tr>
                                <tr><td style='padding:16px 20px; border-bottom:1px solid #e2e8f0;'>
                                    <table width='100%' cellpadding='0' cellspacing='0'>
                                        <tr><td style='color:#666; font-size:14px;'>🎫 Ticket ID</td>
                                            <td style='color:#2d3748; font-size:15px; font-weight:500; text-align:right;'>#{ticketId}</td>
                                        </tr>
                                    </table>
                                </td></tr>
                                <tr><td style='padding:16px 20px;'>
                                    <table width='100%' cellpadding='0' cellspacing='0'>
                                        <tr><td style='color:#666; font-size:14px;'>🔖 Reference</td>
                                            <td style='color:#2d3748; font-size:14px; font-weight:500; text-align:right;'>{reference}</td>
                                        </tr>
                                    </table>
                                </td></tr>
                            </table>
                            <p style='margin-top:24px; color:#777; font-size:15px;'>Enjoy the event! 🎉</p>
                        </td></tr>
                        <tr><td style='background:#f8fafc; padding:20px 40px; text-align:center; border-top:1px solid #e9edf2;'>
                            <p style='margin:0; color:#999; font-size:13px;'>© 2026 TicketFlow · All rights reserved.</p>
                        </td></tr>
                    </table>
                </td></tr>
            </table>
        </body>
        </html>";
    }

    // ------------------------------------------------
    // 5. Ticket Cancellation Email
    // ------------------------------------------------
    public static string GetTicketCancellationEmailHtml(string customerName, string eventName, int ticketId, string reference)
    {
        return $@"
        <!DOCTYPE html>
        <html>
        <head><meta charset='UTF-8'></head>
        <body style='margin:0; padding:0; background:#f4f7fc; font-family: 'Segoe UI', Arial, sans-serif;'>
            <table width='100%' cellpadding='0' cellspacing='0' style='background:#f4f7fc;'>
                <tr><td align='center' style='padding:20px 0;'>
                    <table width='600' cellpadding='0' cellspacing='0' style='background:#ffffff; border-radius:12px; box-shadow:0 4px 12px rgba(0,0,0,0.08); overflow:hidden;'>
                        <tr><td style='background:linear-gradient(135deg, #E74C3C, #C0392B); padding:30px 40px; text-align:center;'>
                            <h1 style='margin:0; color:#ffffff; font-size:26px; font-weight:600;'>❌ Ticket Cancelled</h1>
                            <p style='margin:6px 0 0; color:rgba(255,255,255,0.85); font-size:15px;'>Your request has been processed</p>
                        </td></tr>
                        <tr><td style='padding:40px 40px 30px;'>
                            <p style='margin:0 0 8px; color:#2c3e50; font-size:18px; font-weight:500;'>Hi {customerName},</p>
                            <p style='margin:0 0 20px; color:#555; font-size:16px; line-height:1.6;'>
                                Your ticket <strong style='color:#E74C3C;'>#{ticketId}</strong> for <strong>{eventName}</strong> has been cancelled as requested.
                            </p>
                            <div style='background:#fef0ef; border-left:4px solid #E74C3C; padding:16px 20px; border-radius:4px; margin-bottom:24px;'>
                                <p style='margin:0; color:#333; font-size:15px;'>
                                    <strong>Reference:</strong> {reference}
                                </p>
                            </div>
                            <p style='margin:0; color:#777; font-size:14px;'>If this was not you, please contact support immediately.</p>
                        </td></tr>
                        <tr><td style='background:#f8fafc; padding:20px 40px; text-align:center; border-top:1px solid #e9edf2;'>
                            <p style='margin:0; color:#999; font-size:13px;'>© 2026 TicketFlow · All rights reserved.</p>
                        </td></tr>
                    </table>
                </td></tr>
            </table>
        </body>
        </html>";
    }
}
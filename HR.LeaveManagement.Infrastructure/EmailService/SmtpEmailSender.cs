using HR.LeaveManagement.Application.Contracts.Email;
using HR.LeaveManagement.Application.Models.Email;
using MailKit.Net.Smtp;
using MailKit.Security;
using Microsoft.Extensions.Options;
using MimeKit;

namespace HR.LeaveManagement.Infrastructure.EmailService
{
    // Sends through any SMTP server: a local test inbox such as smtp4dev while developing,
    // or a real mail server (Gmail, Outlook, Mailgun, your company's server) in production.
    public class SmtpEmailSender : IEmailSender
    {
        private readonly EmailSettings _settings;

        public SmtpEmailSender(IOptions<EmailSettings> settings)
        {
            _settings = settings.Value;
        }

        // Returns false when there is nothing to send. Throws when the server cannot be
        // reached or refuses the message, so the caller can log the reason.
        public async Task<bool> SendEmailAsync(EmailMessage email)
        {
            if (string.IsNullOrWhiteSpace(email.To) || string.IsNullOrWhiteSpace(_settings.FromAdress))
            {
                return false;
            }

            var message = new MimeMessage();
            message.From.Add(new MailboxAddress(_settings.FromName, _settings.FromAdress));
            message.To.Add(MailboxAddress.Parse(email.To));
            message.Subject = email.Subject ?? string.Empty;
            message.Body = new TextPart("plain") { Text = email.Body ?? string.Empty };

            var smtp = _settings.Smtp;
            using var client = new SmtpClient();
            await client.ConnectAsync(smtp.Host, smtp.Port, ParseSecurity(smtp.Security));
            if (!string.IsNullOrEmpty(smtp.UserName))
            {
                await client.AuthenticateAsync(smtp.UserName, smtp.Password ?? string.Empty);
            }
            await client.SendAsync(message);
            await client.DisconnectAsync(true);
            return true;
        }

        private static SecureSocketOptions ParseSecurity(string? security) => security?.Trim().ToLowerInvariant() switch
        {
            "starttls" => SecureSocketOptions.StartTls,
            "sslonconnect" or "ssl" => SecureSocketOptions.SslOnConnect,
            "auto" => SecureSocketOptions.Auto,
            _ => SecureSocketOptions.None
        };
    }
}

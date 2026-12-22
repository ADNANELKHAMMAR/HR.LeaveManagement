using HR.LeaveManagement.Application.Contracts.Email;
using HR.LeaveManagement.Application.Exceptions;
using HR.LeaveManagement.Application.Models.Email;
using MediatR;
using System.Net.Mail;

namespace HR.LeaveManagement.Application.Features.Email.Commands.SendTestEmail
{
    public class SendTestEmailCommandHandler : IRequestHandler<SendTestEmailCommand, SendTestEmailResult>
    {
        private readonly IEmailSender _emailSender;

        public SendTestEmailCommandHandler(IEmailSender emailSender)
        {
            _emailSender = emailSender;
        }

        public async Task<SendTestEmailResult> Handle(SendTestEmailCommand request, CancellationToken cancellationToken)
        {
            if (!MailAddress.TryCreate(request.To, out _))
            {
                throw new BadRequestException("Enter a valid email address.");
            }

            try
            {
                var sent = await _emailSender.SendEmailAsync(new EmailMessage
                {
                    To = request.To,
                    Subject = "HR Leave Management: test email",
                    Body = $"This is a test email from HR Leave Management, sent {DateTime.Now:F}. If you can read it, email is working."
                });
                return sent
                    ? new SendTestEmailResult { Sent = true }
                    : new SendTestEmailResult { Error = "The mail service did not send it. Check EmailSettings (provider, sender address, API key)." };
            }
            catch (Exception ex)
            {
                // Shown to the administrator who asked for the test, so they can fix the settings.
                return new SendTestEmailResult { Error = ex.Message };
            }
        }
    }
}

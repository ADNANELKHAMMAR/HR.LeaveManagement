using MediatR;

namespace HR.LeaveManagement.Application.Features.Email.Commands.SendTestEmail
{
    // Sends one test message so an administrator can check the mail settings.
    public class SendTestEmailCommand : IRequest<SendTestEmailResult>
    {
        public string To { get; set; } = string.Empty;
    }

    public class SendTestEmailResult
    {
        public bool Sent { get; set; }
        public string? Error { get; set; }
    }
}

using HR.LeaveManagement.Application.Contracts.Email;
using HR.LeaveManagement.Application.Contracts.Identity;
using HR.LeaveManagement.Application.Contracts.Logging;
using HR.LeaveManagement.Application.Models.Email;

namespace HR.LeaveManagement.Application.Features.LeaveRequest.Shared
{
    public interface ILeaveRequestNotifier
    {
        // Emails the employee who made the request. A failure is logged, never thrown:
        // the leave change itself has already succeeded.
        Task NotifyEmployeeAsync(Domain.LeaveRequest leaveRequest, string subject, string body);
    }

    public class LeaveRequestNotifier : ILeaveRequestNotifier
    {
        private readonly IEmailSender _emailSender;
        private readonly IUserService _userService;
        private readonly IAppLogger<LeaveRequestNotifier> _logger;

        public LeaveRequestNotifier(IEmailSender emailSender, IUserService userService, IAppLogger<LeaveRequestNotifier> logger)
        {
            _emailSender = emailSender;
            _userService = userService;
            _logger = logger;
        }

        public async Task NotifyEmployeeAsync(Domain.LeaveRequest leaveRequest, string subject, string body)
        {
            try
            {
                var employee = await _userService.GetEmployee(leaveRequest.RequestingEmployeeId);
                if (string.IsNullOrWhiteSpace(employee?.Email))
                {
                    _logger.LogWarning("No email address for employee {EmployeeId}; '{Subject}' not sent.",
                        leaveRequest.RequestingEmployeeId, subject);
                    return;
                }

                var sent = await _emailSender.SendEmailAsync(new EmailMessage
                {
                    To = employee.Email,
                    Subject = subject,
                    Body = body
                });
                if (!sent)
                {
                    _logger.LogWarning("Email '{Subject}' to {Email} was not accepted by the mail service.", subject, employee.Email);
                }
            }
            catch (Exception ex)
            {
                _logger.LogWarning("Email '{Subject}' for leave request {Id} failed: {Error}", subject, leaveRequest.Id, ex.Message);
            }
        }
    }
}

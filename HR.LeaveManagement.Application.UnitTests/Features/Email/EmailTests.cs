using Application.Models.Identity;
using HR.LeaveManagement.Application.Contracts.Email;
using HR.LeaveManagement.Application.Contracts.Identity;
using HR.LeaveManagement.Application.Contracts.Logging;
using HR.LeaveManagement.Application.Exceptions;
using HR.LeaveManagement.Application.Features.Email.Commands.SendTestEmail;
using HR.LeaveManagement.Application.Features.LeaveRequest.Shared;
using HR.LeaveManagement.Application.Models.Email;
using HR.LeaveManagement.Domain;
using Moq;
using Shouldly;

namespace HR.LeaveManagement.Application.UnitTests.Features.Email
{
    public class LeaveRequestNotifierTests
    {
        private readonly Mock<IEmailSender> _sender = new();
        private readonly Mock<IUserService> _users = new();
        private readonly Mock<IAppLogger<LeaveRequestNotifier>> _logger = new();
        private readonly LeaveRequest _request = new() { Id = 1, RequestingEmployeeId = "emp-1" };

        private LeaveRequestNotifier Notifier() => new(_sender.Object, _users.Object, _logger.Object);

        [Fact]
        public async Task Sends_To_The_Employees_Address()
        {
            _users.Setup(u => u.GetEmployee("emp-1")).ReturnsAsync(new Employee { Id = "emp-1", Email = "emp1@example.com" });
            _sender.Setup(s => s.SendEmailAsync(It.IsAny<EmailMessage>())).ReturnsAsync(true);

            await Notifier().NotifyEmployeeAsync(_request, "Subject", "Body");

            _sender.Verify(s => s.SendEmailAsync(It.Is<EmailMessage>(m =>
                m.To == "emp1@example.com" && m.Subject == "Subject" && m.Body == "Body")), Times.Once);
            _logger.Verify(l => l.LogWarning(It.IsAny<string>(), It.IsAny<object[]>()), Times.Never);
        }

        [Fact]
        public async Task Skips_And_Logs_When_Employee_Has_No_Address()
        {
            _users.Setup(u => u.GetEmployee("emp-1")).ReturnsAsync(new Employee { Id = "emp-1", Email = "" });

            await Notifier().NotifyEmployeeAsync(_request, "Subject", "Body");

            _sender.Verify(s => s.SendEmailAsync(It.IsAny<EmailMessage>()), Times.Never);
            _logger.Verify(l => l.LogWarning(It.IsAny<string>(), It.IsAny<object[]>()), Times.Once);
        }

        [Fact]
        public async Task Logs_But_Does_Not_Throw_When_Sending_Fails()
        {
            _users.Setup(u => u.GetEmployee("emp-1")).ReturnsAsync(new Employee { Id = "emp-1", Email = "emp1@example.com" });
            _sender.Setup(s => s.SendEmailAsync(It.IsAny<EmailMessage>())).ThrowsAsync(new InvalidOperationException("server down"));

            await Should.NotThrowAsync(() => Notifier().NotifyEmployeeAsync(_request, "Subject", "Body"));

            _logger.Verify(l => l.LogWarning(It.IsAny<string>(), It.IsAny<object[]>()), Times.Once);
        }
    }

    public class SendTestEmailCommandHandlerTests
    {
        private readonly Mock<IEmailSender> _sender = new();

        [Fact]
        public async Task Reports_Sent()
        {
            _sender.Setup(s => s.SendEmailAsync(It.IsAny<EmailMessage>())).ReturnsAsync(true);

            var result = await new SendTestEmailCommandHandler(_sender.Object)
                .Handle(new SendTestEmailCommand { To = "admin@example.com" }, default);

            result.Sent.ShouldBeTrue();
            result.Error.ShouldBeNull();
        }

        [Fact]
        public async Task Reports_The_Servers_Error()
        {
            _sender.Setup(s => s.SendEmailAsync(It.IsAny<EmailMessage>())).ThrowsAsync(new InvalidOperationException("Connection refused"));

            var result = await new SendTestEmailCommandHandler(_sender.Object)
                .Handle(new SendTestEmailCommand { To = "admin@example.com" }, default);

            result.Sent.ShouldBeFalse();
            result.Error.ShouldBe("Connection refused");
        }

        [Fact]
        public async Task Rejects_An_Invalid_Address()
        {
            await Should.ThrowAsync<BadRequestException>(() => new SendTestEmailCommandHandler(_sender.Object)
                .Handle(new SendTestEmailCommand { To = "not-an-address" }, default));
        }
    }
}

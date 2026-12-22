using HR.LeaveManagement.Application.Models.Email;
using HR.LeaveManagement.Infrastructure.EmailService;
using Microsoft.Extensions.Options;
using netDumbster.smtp;
using Shouldly;

namespace HR.LeaveManagement.Application.IntegrationTests.Email
{
    // Sends real SMTP traffic to an in-memory SMTP server and checks what arrived.
    public class SmtpEmailSenderTests : IDisposable
    {
        private readonly SimpleSmtpServer _server;

        public SmtpEmailSenderTests()
        {
            _server = SimpleSmtpServer.Start();   // free port chosen automatically
        }

        public void Dispose() => _server.Dispose();

        private SmtpEmailSender Sender(string from = "hr@example.com") => new(Options.Create(new EmailSettings
        {
            Provider = "Smtp",
            FromAdress = from,
            FromName = "HR Leave",
            Smtp = new SmtpSettings { Host = "localhost", Port = _server.Configuration.Port, Security = "None" }
        }));

        [Fact]
        public async Task Sends_Message_To_Recipient()
        {
            var sent = await Sender().SendEmailAsync(new EmailMessage
            {
                To = "employee@example.com",
                Subject = "Leave Request created",
                Body = "Your leave request has been created."
            });

            sent.ShouldBeTrue();
            _server.ReceivedEmailCount.ShouldBe(1);
            var email = _server.ReceivedEmail[0];
            email.ToAddresses.Single().Address.ShouldBe("employee@example.com");
            email.FromAddress.Address.ShouldBe("hr@example.com");
            email.Headers["Subject"].ShouldBe("Leave Request created");
            email.MessageParts[0].BodyData.ShouldContain("Your leave request has been created.");
        }

        [Fact]
        public async Task Returns_False_Without_Recipient()
        {
            var sent = await Sender().SendEmailAsync(new EmailMessage { To = "", Subject = "s", Body = "b" });

            sent.ShouldBeFalse();
            _server.ReceivedEmailCount.ShouldBe(0);
        }

        [Fact]
        public async Task Returns_False_Without_Sender_Address()
        {
            var sent = await Sender(from: "").SendEmailAsync(new EmailMessage { To = "employee@example.com", Subject = "s", Body = "b" });

            sent.ShouldBeFalse();
        }

        [Fact]
        public async Task Throws_When_Server_Is_Unreachable()
        {
            var sender = new SmtpEmailSender(Options.Create(new EmailSettings
            {
                FromAdress = "hr@example.com",
                Smtp = new SmtpSettings { Host = "localhost", Port = 1, Security = "None" }
            }));

            await Should.ThrowAsync<Exception>(() =>
                sender.SendEmailAsync(new EmailMessage { To = "employee@example.com", Subject = "s", Body = "b" }));
        }
    }
}

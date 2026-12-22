
using AutoMapper;
using HR.LeaveManagement.Application.Contracts.DaysCalculation;
using HR.LeaveManagement.Application.Contracts.Email;
using HR.LeaveManagement.Application.Contracts.Logging;
using HR.LeaveManagement.Application.Models.Email;
using HR.LeaveManagement.Infrastructure.EmailService;
using HR.LeaveManagement.Infrastructure.Logging;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace HR.LeaveManagement.Infrastructure
{
    public static class InfrastructureServicesRegistration
    {
        public static  IServiceCollection GetInfrastructureServices(this IServiceCollection services , IConfiguration configuration)
        {
            services.Configure<EmailSettings>(configuration.GetSection("EmailSettings"));
            // EmailSettings:Provider picks how mail goes out: "Smtp" (default) or "SendGrid".
            var provider = configuration.GetValue<string>("EmailSettings:Provider") ?? "Smtp";
            if (provider.Equals("SendGrid", StringComparison.OrdinalIgnoreCase))
            {
                services.AddTransient<IEmailSender, SendGridEmailSender>();
            }
            else
            {
                services.AddTransient<IEmailSender, SmtpEmailSender>();
            }
            services.AddScoped(typeof(IAppLogger<>),typeof(LoggerAdapter<>));
            services.AddScoped<ILeaveCalculator,SimpleLeaveCalculator>();
            return services;
        }
    }
}

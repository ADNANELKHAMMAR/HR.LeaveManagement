using HR.LeaveManagement.Application.Contracts.Logging;
using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading.Tasks;

namespace HR.LeaveManagement.Application.Behaviors
{
    public class LoggingBehavior<TRequest, TResponse> : IPipelineBehavior<TRequest, TResponse>
    {
        private readonly IAppLogger<LoggingBehavior<TRequest, TResponse>> _logger;

        public LoggingBehavior(IAppLogger<LoggingBehavior<TRequest, TResponse>> logger)
        {
            _logger = logger;
        }

        public async Task<TResponse> Handle(TRequest request, RequestHandlerDelegate<TResponse> next, CancellationToken cancellationToken)
        {
            _logger.LogInformation(
                "Handling {RequestName} with data {@Request}", typeof(TRequest).Name, request);
            var response = await next();
            _logger.LogInformation(
            "Handled {RequestName}", typeof(TRequest).Name);

            return response;
        }
    }
}

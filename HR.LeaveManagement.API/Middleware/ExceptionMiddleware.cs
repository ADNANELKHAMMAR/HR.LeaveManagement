using AutoMapper.Internal;
using FluentValidation;
using HR.LeaveManagement.API.Models;
using HR.LeaveManagement.Application.Exceptions;
using HR.LeaveManagement.Domain.Exceptions;
using Microsoft.AspNetCore.Http.HttpResults;
using System.Net;

namespace HR.LeaveManagement.API.Middleware
{
    public class ExceptionMiddleware
    {
        private readonly RequestDelegate _next;
        private readonly ILogger<ExceptionMiddleware> _logger;
        private readonly IHostEnvironment _environment;

        public ExceptionMiddleware(RequestDelegate next , ILogger<ExceptionMiddleware> logger, IHostEnvironment environment)
        {
            _environment = environment;
            this._next = next;
            _logger = logger;
        }
        public async Task InvokeAsync(HttpContext httpContext)
        {
            try
            {
                await _next(httpContext);
            }
            catch (Exception ex)
            {
                await HandleExceptionAsync(httpContext, ex);
            }
        }

        private async Task HandleExceptionAsync(HttpContext httpContext, Exception ex)
        {
            HttpStatusCode statusCode = HttpStatusCode.InternalServerError;
            CustomProblemDetails Problem = new();
            switch(ex)
            {
                case BadRequestException badRequest:
                    statusCode = HttpStatusCode.BadRequest;
                    Problem = new CustomProblemDetails
                    {
                        Title = badRequest.Message,
                        Status = (int)statusCode,
                        Detail = badRequest.InnerException?.Message,
                        Type = nameof(BadRequestException),
                        Errors = badRequest.ValidationErrors
                    };

                    break;
                case NotFoundException notFound:
                    statusCode = HttpStatusCode.NotFound;
                    Problem = new CustomProblemDetails
                    {
                        Title = notFound.Message,
                        Status = (int)statusCode,
                        Detail = notFound.InnerException?.Message,
                        Type = nameof(NotFoundException)
                    };
                    break;
                case DomainException domainEx:
                    statusCode = HttpStatusCode.BadRequest;
                    Problem = new CustomProblemDetails
                    {
                        Title = domainEx.Message,
                        Status = (int)statusCode,
                        Type = nameof(DomainException)
                    };
                    break;
                case ForbiddenException forbidden:
                    statusCode = HttpStatusCode.Forbidden;
                    Problem = new CustomProblemDetails
                    {
                        Title = forbidden.Message,
                        Status = (int)statusCode,
                        Type = nameof(ForbiddenException)
                    };
                    break;
                case ValidationException validationEx:
                    statusCode = HttpStatusCode.BadRequest;
                    Problem = new CustomProblemDetails
                    {
                        Title = "Validation failed",
                        Status = (int)statusCode,
                        Type = nameof(ValidationException),
                        Errors = validationEx.Errors
                            .GroupBy(e => e.PropertyName)
                            .ToDictionary(
                                g => g.Key,
                                g => g.Select(e => e.ErrorMessage).ToArray())
                    };
                    break;
                default:
                    // Internals (message, stack trace) are shown only while developing;
                    // in production they stay in the log.
                    Problem = new CustomProblemDetails
                    {
                        Title = _environment.IsDevelopment() ? ex.Message : "An unexpected error occurred.",
                        Status = (int)statusCode,
                        Detail = _environment.IsDevelopment() ? ex.StackTrace : null,
                        Type = nameof(HttpStatusCode.InternalServerError)
                    };
                break;
                
            }
            _logger.LogError(ex, "Unhandled exception");
            httpContext.Response.StatusCode = (int)statusCode;
            await httpContext.Response.WriteAsJsonAsync(Problem);
        }
    }
}

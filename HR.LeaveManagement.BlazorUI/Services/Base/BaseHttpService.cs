using Blazored.LocalStorage;
using System.Text.Json;

namespace HR.LeaveManagement.BlazorUI.Services.Base
{
    public class BaseHttpService
    {
        protected IClient _client;
        protected readonly ILocalStorageService _localService;
        public BaseHttpService(IClient client, ILocalStorageService localService)
        {
            _client = client;
            _localService = localService;
        }

        protected Response<T> ConvertApiException<T>(ApiException ex)
        {
            var (title, errors) = ReadProblemDetails(ex.Response);

            return ex.StatusCode switch
            {
                400 => new Response<T>
                {
                    // Show the API's own validation messages; fall back to its title.
                    Message = errors.Count > 0 ? string.Join(" ", errors) : title ?? "Some of the data you entered is not valid.",
                    ValidationErrors = string.Join(Environment.NewLine, errors),
                    Success = false
                },
                401 => new Response<T> { Message = "Your session has expired. Please sign in again.", Success = false },
                403 => new Response<T> { Message = "You don't have permission to do this.", Success = false },
                404 => new Response<T> { Message = title ?? "The record was not found.", Success = false, ValidationErrors = ex.Response },
                _ => new Response<T> { Message = "Something went wrong on the server. Please try again later.", Success = false, ValidationErrors = ex.Response }
            };
        }

        // The API answers errors with problem details: { "title": "...", "errors": { "Field": ["msg"] } }
        private static (string? Title, List<string> Errors) ReadProblemDetails(string? body)
        {
            var errors = new List<string>();
            if (string.IsNullOrWhiteSpace(body))
            {
                return (null, errors);
            }

            try
            {
                using var doc = JsonDocument.Parse(body);
                var root = doc.RootElement;
                string? title = root.TryGetProperty("title", out var t) && t.ValueKind == JsonValueKind.String ? t.GetString() : null;

                if (root.TryGetProperty("errors", out var errs) && errs.ValueKind == JsonValueKind.Object)
                {
                    foreach (var field in errs.EnumerateObject())
                    {
                        if (field.Value.ValueKind == JsonValueKind.Array)
                        {
                            errors.AddRange(field.Value.EnumerateArray()
                                .Where(e => e.ValueKind == JsonValueKind.String)
                                .Select(e => e.GetString()!)
                                .Where(e => !string.IsNullOrWhiteSpace(e)));
                        }
                    }
                }

                return (title, errors.Distinct().ToList());
            }
            catch (JsonException)
            {
                return (null, errors);
            }
        }
    }
}

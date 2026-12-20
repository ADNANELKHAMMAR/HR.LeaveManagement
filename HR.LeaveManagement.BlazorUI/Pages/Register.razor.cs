using HR.LeaveManagement.BlazorUI.Contracts;
using HR.LeaveManagement.BlazorUI.Models;
using HR.LeaveManagement.BlazorUI.Services.Base;
using Microsoft.AspNetCore.Components;

namespace HR.LeaveManagement.BlazorUI.Pages
{
    public partial class Register
    {
        public RegisterVM Model { get; set; } = new();
        [Inject] public NavigationManager NavigationManager { get; set; } = default!;
        [Inject] private IAuthenticationService _authenticationService { get; set; } = default!;

        public string Message { get; set; } = string.Empty;
        private bool isBusy;

        protected async Task HandleRegister()
        {
            Message = string.Empty;
            isBusy = true;
            try
            {
                var result = await _authenticationService.RegisterAsync(Model.FirstName, Model.LastName, Model.Username, Model.Email, Model.Password);
                if (result)
                {
                    NavigationManager.NavigateTo("/login");
                    return;
                }
                Message = "We couldn't create your account. Please check your details and try again.";
            }
            catch (ApiException ex)
            {
                // The API explains why (e.g. email taken, password too weak) in the problem details.
                Message = ReadReason(ex.Response)
                          ?? "We couldn't create your account. The email or username may already be in use, or the password doesn't meet the requirements.";
            }
            catch (HttpRequestException)
            {
                Message = "We can't reach the server. Check that the API is running.";
            }
            finally
            {
                isBusy = false;
            }
        }

        // Identity lists its reasons as "•reason one•reason two".
        private static string? ReadReason(string? body)
        {
            try
            {
                using var doc = System.Text.Json.JsonDocument.Parse(body ?? "");
                var root = doc.RootElement;
                // Identity's own reasons (email taken, password rules)
                if (root.TryGetProperty("detail", out var d) && d.ValueKind == System.Text.Json.JsonValueKind.String && d.GetString() is { Length: > 0 } detail)
                {
                    return string.Join(" ", detail.Split('•', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries));
                }
                // Model validation errors: { "errors": { "Password": ["..."] } }
                if (root.TryGetProperty("errors", out var errs) && errs.ValueKind == System.Text.Json.JsonValueKind.Object)
                {
                    var messages = errs.EnumerateObject().SelectMany(f => f.Value.EnumerateArray()).Select(m => m.GetString()).Where(m => !string.IsNullOrEmpty(m));
                    var text = string.Join(" ", messages);
                    if (text.Length > 0) return text;
                }
            }
            catch (System.Text.Json.JsonException) { }
            return null;
        }
    }
}

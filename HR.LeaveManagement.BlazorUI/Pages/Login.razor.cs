using HR.LeaveManagement.BlazorUI.Contracts;
using HR.LeaveManagement.BlazorUI.Models;
using HR.LeaveManagement.BlazorUI.Services.Base;
using Microsoft.AspNetCore.Components;

namespace HR.LeaveManagement.BlazorUI.Pages
{
    public partial class Login
    {
        public LoginVm Model { get; set; } = new();
        [Inject] public NavigationManager NavigationManager { get; set; } = default!;
        [Inject] private IAuthenticationService _authenticationService { get; set; } = default!;

        public string Message { get; set; } = string.Empty;
        private bool isBusy;

        protected async Task HandleLogin()
        {
            Message = string.Empty;
            isBusy = true;
            try
            {
                if (await _authenticationService.AuthenticateAsync(Model.Email, Model.Password))
                {
                    NavigationManager.NavigateTo("/");
                    return;
                }
                Message = "That email and password don't match.";
            }
            catch (ApiException)
            {
                // The API rejects unknown users and wrong passwords with an error status.
                Message = "That email and password don't match.";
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
    }
}

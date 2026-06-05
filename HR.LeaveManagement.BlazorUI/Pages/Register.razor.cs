using HR.LeaveManagement.BlazorUI.Contracts;
using HR.LeaveManagement.BlazorUI.Models;
using Microsoft.AspNetCore.Components;
using Microsoft.JSInterop;

namespace HR.LeaveManagement.BlazorUI.Pages
{
    public partial class Register
    {
        [Inject]
        protected IJSRuntime JS { get; set; }
        public RegisterVM Model { get; set; }

        public NavigationManager NavigationManager { get; set; }
        public string Message { get; set; }
        [Inject]
        private IAuthenticationService _authenticationService { get; set; }
        protected override void OnInitialized()
        {
            Model = new RegisterVM();
        }

        private async Task HandleSubmit()
        {
            bool IsValid = await JS.InvokeAsync<bool>("registerValidation.validateForm");
            if (!IsValid)
                return;
            await HandleRegister();
        }
        protected async Task HandleRegister()
        {
            var result = await _authenticationService.
                RegisterAsync(Model.FirstName, Model.LastName, Model.Username, Model.Email, Model.Password);
            if (result)
            {
                NavigationManager.NavigateTo("/");
                return;
            }
            else
                Message = "something went wrong";
            StateHasChanged();
        }
    }
}
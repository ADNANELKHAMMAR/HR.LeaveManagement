using HR.LeaveManagement.BlazorUI.Contracts;
using HR.LeaveManagement.BlazorUI.Models.LeaveRequests;
using HR.LeaveManagement.BlazorUI.Providers;
using Microsoft.AspNetCore.Components;
using Microsoft.AspNetCore.Components.Authorization;

namespace HR.LeaveManagement.BlazorUI.Pages
{
    public partial class Index
    {
        [Inject]
        private AuthenticationStateProvider _authenticationStateProvider { get; set; }
        [Inject]
        private NavigationManager _navigationManager { get; set; }
        [Inject]
        public IAuthenticationService AuthenticationService { get; set; }
        private List<LeaveRequestVM> recentRequests = new();
        [Inject]
        private ILeaveRequestService leaveRequestService { get; set; }
        //[Inject]
        //private ILeaveTypeService leaveTypeService { get; set; }

        string userName = "";
        private int usedLeaveDays = 5;
        private int pendingRequests = 0;
        int availableLeaveDays = 21;
        protected async override Task OnInitializedAsync()
        {
            var context = await ((ApiAuthenticationStateProvider)_authenticationStateProvider).GetAuthenticationStateAsync();
             userName = context.User?.Identity?.Name;
            var EmployeeLeaveVm = await leaveRequestService.GetUserLeaveRequestList();
            recentRequests = EmployeeLeaveVm.LeaveRequests;
             pendingRequests = recentRequests.Where(l => l.Cancelled == false || l.Approved == false).Count();
            // usedLeaveDays = recentRequests.Where(l => l.Approved == true ).Count(l=>l.);
             usedLeaveDays = 5;
             availableLeaveDays = 21;
            // Load user data and recent requests
            //     // userName = await userService.GetCurrentUserName();
            //     // availableLeaveDays = await leaveService.GetAvailableLeaveDays();
            //     // recentRequests = await leaveRequestService.GetRecentRequests();

        }
        protected void goToLogin()
        {
            _navigationManager.NavigateTo("login/");
        }
        protected async void Logout()
        {
            await AuthenticationService.Logout();
            //_navigationManager.NavigateTo("/");
        }
        protected void goToRegister()
        {
            _navigationManager.NavigateTo("register/");
        }
    }
}
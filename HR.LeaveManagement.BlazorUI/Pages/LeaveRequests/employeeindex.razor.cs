using HR.LeaveManagement.BlazorUI.Contracts;
using HR.LeaveManagement.BlazorUI.Models.LeaveRequests;
using Microsoft.AspNetCore.Components;
using System.Runtime.CompilerServices;
using System.Xml.Serialization;

namespace HR.LeaveManagement.BlazorUI.Pages.LeaveRequests
{
    public partial class Employeeindex
    {

        [Inject] ILeaveRequestService leaveRequestService {  get; set; }
        [Inject] NavigationManager navigationManager { get; set; }
        public EmployeeLeaveRequestViewVM model { get; set; } = new();
        public string Message { get; set; } = string.Empty;

        protected async override Task OnInitializedAsync()
        {
            model = await leaveRequestService.GetUserLeaveRequestList();
        }
        protected async Task CancelRequestAsync(int reqId)
        {
            var response = await leaveRequestService.CancelLeaveRequest(reqId);
            if (response.Success)
            {
                StateHasChanged();
            }
            else
                Message = response.Message;
        
        }
    } 
}
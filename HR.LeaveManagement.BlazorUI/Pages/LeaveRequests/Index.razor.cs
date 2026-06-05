using HR.LeaveManagement.BlazorUI.Contracts;
using HR.LeaveManagement.BlazorUI.Models.LeaveRequests;
using Microsoft.AspNetCore.Components;
using System.Runtime.CompilerServices;
using System.Xml.Serialization;

namespace HR.LeaveManagement.BlazorUI.Pages.LeaveRequests
{
    public partial class Index
    {
        [Inject] ILeaveRequestService leaveRequestService { get; set; }
        [Inject] NavigationManager navigationManager { get; set; }
        public AdminLeaveRequestViewVM model { get; set; } = new();
        protected async override Task OnInitializedAsync()
        {
            model = await leaveRequestService.GetAdminLeaveRequestList();
        }
        void GoToDetails(int id)
        {
            navigationManager.NavigateTo($"/leaverequests/details/{id}");
        }
    }
}
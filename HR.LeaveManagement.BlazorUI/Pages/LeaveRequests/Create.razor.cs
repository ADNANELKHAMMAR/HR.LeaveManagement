using HR.LeaveManagement.BlazorUI.Contracts;
using HR.LeaveManagement.BlazorUI.Models.LeaveRequests;
using HR.LeaveManagement.BlazorUI.Models.LeaveTypes;
using Microsoft.AspNetCore.Components;
using System.Runtime.CompilerServices;

namespace HR.LeaveManagement.BlazorUI.Pages.LeaveRequests
{
    public partial class Create
    {
        [Inject] 
        ILeaveTypeService leaveTypeService { get; set; }
        [Inject]
        ILeaveRequestService leaveRequestService { get; set; }
        [Inject]
        NavigationManager navigationManager { get; set; }
         LeaveRequestVM LeaveRequest {  get; set; } = new LeaveRequestVM() { StartDate = DateTime.Today, EndDate = DateTime.Today.AddDays(1) };
        List<LeaveTypeVM> leaveTypeVMs { get; set; } = new List<LeaveTypeVM>();
        private string _minDate;
        protected override async Task OnInitializedAsync()
        {
            leaveTypeVMs = await leaveTypeService.GetLeaveTypes();
            //_minDate = DateTimeOffset.Now.ToString("MM-dd-yyyy");
        }
        private async Task HandleValidSubmit()
        {
            //bool IsValid = 
            await leaveRequestService.CreateLeaveRequest(LeaveRequest);
            navigationManager.NavigateTo("/leaveRequests/");
        }
    }
}
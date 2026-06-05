using HR.LeaveManagement.BlazorUI.Contracts;
using HR.LeaveManagement.BlazorUI.Models.LeaveTypes;
using HR.LeaveManagement.BlazorUI.Services.Base;
using Microsoft.AspNetCore.Components;

namespace HR.LeaveManagement.BlazorUI.Pages.LeaveTypes
{
    public partial class Create
    {
        protected string Message=string.Empty;
        LeaveTypeVM Model {  get; set; }
        [Inject]
        private ILeaveTypeService leaveTypeService { get; set; }
        [Inject]
        private NavigationManager navigationManager { get; set; }
        protected override void OnInitialized()
        {
            Model = new LeaveTypeVM();
        }
        protected async Task CreateLeaveType()
        {
            var response = await leaveTypeService.CreateLeaveType(Model);
            if (response.Success)
            {
                navigationManager.NavigateTo("/leavetypes");
            }
            else
                Message = response.Message;
        }
    }
}
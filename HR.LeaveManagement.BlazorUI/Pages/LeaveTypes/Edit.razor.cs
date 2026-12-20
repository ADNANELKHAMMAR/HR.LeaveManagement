using HR.LeaveManagement.BlazorUI.Contracts;
using HR.LeaveManagement.BlazorUI.Models.LeaveTypes;
using Microsoft.AspNetCore.Components;

namespace HR.LeaveManagement.BlazorUI.Pages.LeaveTypes
{
    public partial class Edit
    {
        private string Message = string.Empty;
        private string classB = string.Empty;
        private bool IsSuccess;

        LeaveTypeVM? Model { get; set; }
        [Parameter] public int id { get; set; }
        [Inject] private ILeaveTypeService leaveTypeService { get; set; } = default!;

        protected override async Task OnInitializedAsync()
        {
            Model = await leaveTypeService.GetLeaveTypeDetails(id);
        }

        protected async Task EditLeaveType()
        {
            var response = await leaveTypeService.UpdateLeaveType(id, Model!);
            IsSuccess = response.Success;
            classB = IsSuccess ? "alert-success" : "alert-danger";
            Message = IsSuccess ? "Changes saved." : response.Message;
        }
    }
}

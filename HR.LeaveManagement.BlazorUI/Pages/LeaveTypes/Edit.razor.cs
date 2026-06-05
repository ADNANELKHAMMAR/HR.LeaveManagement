using HR.LeaveManagement.BlazorUI.Contracts;
using HR.LeaveManagement.BlazorUI.Models.LeaveTypes;
using Microsoft.AspNetCore.Components;

namespace HR.LeaveManagement.BlazorUI.Pages.LeaveTypes
{
    public partial class Edit
    {
        private string Message ;
        private string classB ;
        //
        LeaveTypeVM Model { get; set; }
        [Parameter]
        public int id { get; set; }
        [Inject]
        private ILeaveTypeService leaveTypeService { get; set; }
        protected override async Task OnInitializedAsync()
        {
            Model = new LeaveTypeVM();
            Model = await leaveTypeService.GetLeaveTypeDetails(id);
        }
        protected async Task EditLeaveType()
        {
            var response = await leaveTypeService.UpdateLeaveType(id, Model);
            if (response.Success)
                classB = "alert alert-success";
            else
                classB = "alert alert-danger";
            Message = response.Message;
        }
    }
}
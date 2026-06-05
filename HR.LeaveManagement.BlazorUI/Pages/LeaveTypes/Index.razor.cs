using HR.LeaveManagement.BlazorUI.Contracts;
using HR.LeaveManagement.BlazorUI.Models.LeaveTypes;
using Microsoft.AspNetCore.Components;
using Microsoft.JSInterop;

namespace HR.LeaveManagement.BlazorUI.Pages.LeaveTypes
{
    public partial class Index : ComponentBase
    {

        [Inject]
        IJSRuntime JS {  get; set; }
        [Inject]
        public NavigationManager NavigationManager { get; set; }
        [Inject]
        public ILeaveTypeService leaveTypeService { get; set; }
        [Inject]
        public ILeaveAllocationService leaveAllocationService { get; set; }
        public List<LeaveTypeVM> LeaveTypes { get; private set; }
        public string Message { get; set; } = string.Empty;
        protected void CreateLeaveType()
        {
            NavigationManager.NavigateTo("/Leavetypes/create/");
        }
        protected void AllocateLeaveType(int id)
        {
             leaveAllocationService.CreateLeaveAllocations(id);
        }
        protected void EditLeaveType(int id)
        {
            NavigationManager.NavigateTo($"/Leavetypes/edit/{id}");
        }
        protected void DetailsLeaveType(int id)
        {
            NavigationManager.NavigateTo($"/Leavetypes/Details/{id}");
        }
        protected async Task DeleteLeaveType(int id)
        {
            bool confirmed = await JS.InvokeAsync<bool>("confirm", "Are you sure you want to delete this item?");
            if (confirmed)
            {
                var response = await leaveTypeService.DeleteLeaveType(id);
                if (response.Success)
                {
                    var leaveType = LeaveTypes.Find(x => x.Id == id);
                    if(leaveType != null)
                    {
                        LeaveTypes.Remove(leaveType);
                        StateHasChanged();
                    }
                }
                else
                    Message = response.Message;
            }
            
        }
        protected override async Task OnInitializedAsync()
        {
            LeaveTypes = await leaveTypeService.GetLeaveTypes();
        }

       
    }
}
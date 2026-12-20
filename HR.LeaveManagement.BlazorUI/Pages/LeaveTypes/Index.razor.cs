using HR.LeaveManagement.BlazorUI.Contracts;
using HR.LeaveManagement.BlazorUI.Models.LeaveTypes;
using Microsoft.AspNetCore.Components;
using Microsoft.JSInterop;

namespace HR.LeaveManagement.BlazorUI.Pages.LeaveTypes
{
    public partial class Index : ComponentBase
    {
        [Inject] IJSRuntime JS { get; set; } = default!;
        [Inject] public NavigationManager NavigationManager { get; set; } = default!;
        [Inject] public ILeaveTypeService leaveTypeService { get; set; } = default!;
        [Inject] public ILeaveAllocationService leaveAllocationService { get; set; } = default!;

        public List<LeaveTypeVM>? LeaveTypes { get; private set; }
        public string Message { get; set; } = string.Empty;
        private bool MessageIsError;

        protected override async Task OnInitializedAsync()
        {
            try
            {
                LeaveTypes = await leaveTypeService.GetLeaveTypes();
            }
            catch (Exception)
            {
                LeaveTypes = new();
                ShowMessage("We couldn't load the leave types. Check that the API is running.", true);
            }
        }

        protected void CreateLeaveType() => NavigationManager.NavigateTo("/leavetypes/create/");

        protected void EditLeaveType(int id) => NavigationManager.NavigateTo($"/Leavetypes/edit/{id}");

        protected async Task AllocateLeaveType(LeaveTypeVM leaveType)
        {
            var confirmed = await JS.InvokeAsync<bool>("confirm",
                $"Give every employee {leaveType.DefaultDays} days of \"{leaveType.Name}\" for {DateTime.Today.Year}? Employees who already have it are skipped.");
            if (!confirmed)
            {
                return;
            }

            var response = await leaveAllocationService.CreateLeaveAllocations(leaveType.Id);
            ShowMessage(response.Success ? $"\"{leaveType.Name}\" was allocated to all employees." : response.Message, !response.Success);
        }

        protected async Task DeleteLeaveType(int id)
        {
            var confirmed = await JS.InvokeAsync<bool>("confirm", "Delete this leave type? This can't be undone.");
            if (!confirmed)
            {
                return;
            }

            var response = await leaveTypeService.DeleteLeaveType(id);
            if (response.Success)
            {
                LeaveTypes?.RemoveAll(x => x.Id == id);
                ShowMessage("Leave type deleted.", false);
            }
            else
            {
                ShowMessage(response.Message, true);
            }
        }

        private void ShowMessage(string message, bool isError)
        {
            Message = message;
            MessageIsError = isError;
        }
    }
}

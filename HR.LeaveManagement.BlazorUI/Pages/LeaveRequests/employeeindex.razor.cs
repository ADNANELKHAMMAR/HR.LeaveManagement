using HR.LeaveManagement.BlazorUI.Contracts;
using HR.LeaveManagement.BlazorUI.Models.LeaveRequests;
using Microsoft.AspNetCore.Components;
using Microsoft.JSInterop;

namespace HR.LeaveManagement.BlazorUI.Pages.LeaveRequests
{
    public partial class Employeeindex
    {
        [Inject] ILeaveRequestService leaveRequestService { get; set; } = default!;
        [Inject] IJSRuntime JS { get; set; } = default!;
        [Inject] IPublicHolidayService Holidays { get; set; } = default!;

        public EmployeeLeaveRequestViewVM model { get; set; } = new();
        public string Message { get; set; } = string.Empty;
        private bool MessageIsError;
        private bool isLoading = true;
        private int? cancellingId;

        protected override async Task OnInitializedAsync()
        {
            await LoadAsync();
            isLoading = false;
        }

        private async Task LoadAsync()
        {
            try
            {
                model = await leaveRequestService.GetUserLeaveRequestList();
                await Holidays.Load(model.LeaveRequests.SelectMany(r => new[] { r.StartDate.Year, r.EndDate.Year }));
            }
            catch (Exception)
            {
                Message = "We couldn't load your requests. Check that the API is running.";
                MessageIsError = true;
            }
        }

        protected async Task CancelRequestAsync(int reqId)
        {
            if (!await JS.InvokeAsync<bool>("confirm", "Cancel this leave request? If it was approved, the days go back to your balance."))
            {
                return;
            }

            cancellingId = reqId;
            var response = await leaveRequestService.CancelLeaveRequest(reqId);
            cancellingId = null;

            MessageIsError = !response.Success;
            Message = response.Success ? "Your request was cancelled." : response.Message;

            // Reload so the status shows the change.
            await LoadAsync();
        }
    }
}

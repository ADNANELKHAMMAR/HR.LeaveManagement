using HR.LeaveManagement.BlazorUI.Contracts;
using HR.LeaveManagement.BlazorUI.Models.LeaveRequests;
using HR.LeaveManagement.BlazorUI.Models.LeaveTypes;
using Microsoft.AspNetCore.Components;

namespace HR.LeaveManagement.BlazorUI.Pages.LeaveRequests
{
    public partial class Create
    {
        [Inject] ILeaveTypeService leaveTypeService { get; set; } = default!;
        [Inject] ILeaveRequestService leaveRequestService { get; set; } = default!;
        [Inject] NavigationManager navigationManager { get; set; } = default!;
        [Inject] IPublicHolidayService Holidays { get; set; } = default!;

        LeaveRequestVM LeaveRequest { get; set; } = new LeaveRequestVM { StartDate = DateTime.Today, EndDate = DateTime.Today };
        List<LeaveTypeVM> leaveTypeVMs { get; set; } = new();
        private readonly string _minDate = DateTime.Today.ToString("yyyy-MM-dd");
        string errorMessage = string.Empty;
        bool isSubmitting;

        protected override async Task OnInitializedAsync()
        {
            leaveTypeVMs = await leaveTypeService.GetLeaveTypes();
            await Holidays.Load(new[] { DateTime.Today.Year, DateTime.Today.Year + 1 });
        }

        // Dates can move into another year: make sure its holidays are loaded for the preview.
        private Task OnDatesChanged() => Holidays.Load(new[] { LeaveRequest.StartDate.Year, LeaveRequest.EndDate.Year });

        private List<HR.LeaveManagement.BlazorUI.Models.PublicHolidayVM> HolidaysInRange =>
            Holidays.HolidaysBetween(LeaveRequest.StartDate.Date, LeaveRequest.EndDate.Date)
                    .Where(h => !HR.LeaveManagement.BlazorUI.Helpers.LeaveDays.IsWeekend(h.Date))
                    .ToList();

        private async Task HandleValidSubmit()
        {
            errorMessage = string.Empty;
            if (LeaveRequest.EndDate.Date < LeaveRequest.StartDate.Date)
            {
                errorMessage = "The last day must be on or after the first day.";
                return;
            }

            isSubmitting = true;
            var response = await leaveRequestService.CreateLeaveRequest(LeaveRequest);
            isSubmitting = false;

            if (response.Success)
            {
                navigationManager.NavigateTo("/leaveRequests/userIndex");
            }
            else
            {
                errorMessage = response.Message;
            }
        }
    }
}

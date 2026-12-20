using HR.LeaveManagement.BlazorUI.Contracts;
using HR.LeaveManagement.BlazorUI.Models.LeaveRequests;
using Microsoft.AspNetCore.Components;

namespace HR.LeaveManagement.BlazorUI.Pages.LeaveRequests
{
    public partial class Index
    {
        [Inject] ILeaveRequestService leaveRequestService { get; set; } = default!;
        [Inject] NavigationManager navigationManager { get; set; } = default!;
        [Inject] IPublicHolidayService Holidays { get; set; } = default!;

        public AdminLeaveRequestViewVM model { get; set; } = new();
        private bool isLoading = true;

        protected override async Task OnInitializedAsync()
        {
            try
            {
                model = await leaveRequestService.GetAdminLeaveRequestList();
                await Holidays.Load(model.LeaveRequests.SelectMany(r => new[] { r.StartDate.Year, r.EndDate.Year }));
            }
            finally
            {
                isLoading = false;
            }
        }

        void GoToDetails(int id) => navigationManager.NavigateTo($"/leaverequests/details/{id}");
    }
}

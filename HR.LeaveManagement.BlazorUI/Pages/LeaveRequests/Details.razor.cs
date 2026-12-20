using HR.LeaveManagement.BlazorUI.Contracts;
using HR.LeaveManagement.BlazorUI.Models.LeaveRequests;
using HR.LeaveManagement.BlazorUI.Services.Base;
using Microsoft.AspNetCore.Components;

namespace HR.LeaveManagement.BlazorUI.Pages.LeaveRequests
{
    public partial class Details
    {
        [Inject] ILeaveRequestService leaveRequestService { get; set; } = default!;
        [Inject] NavigationManager navigationManager { get; set; } = default!;
        [Inject] IPublicHolidayService Holidays { get; set; } = default!;

        [Parameter] public int id { get; set; }

        public LeaveRequestVM? Model { get; private set; }
        private string errorMessage = string.Empty;
        private bool isSaving;

        protected override async Task OnParametersSetAsync()
        {
            Model = await leaveRequestService.GetLeaveRequest(id);
            if (Model != null)
            {
                await Holidays.Load(new[] { Model.StartDate.Year, Model.EndDate.Year });
            }
        }

        async Task ChangeApproval(bool approvalStatus)
        {
            isSaving = true;
            errorMessage = string.Empty;
            try
            {
                await leaveRequestService.ApproveLeaveRequest(id, approvalStatus);
                navigationManager.NavigateTo("/leaverequests/");
            }
            catch (ApiException ex)
            {
                // e.g. the employee no longer has enough days left
                errorMessage = ex.StatusCode == 400
                    ? "This request can't be approved: the employee may not have enough days left, or no allocation exists for that year."
                    : "Something went wrong while saving the decision. Please try again.";
            }
            finally
            {
                isSaving = false;
            }
        }
    }
}

using HR.LeaveManagement.BlazorUI.Contracts;
using HR.LeaveManagement.BlazorUI.Helpers;
using HR.LeaveManagement.BlazorUI.Models.LeaveRequests;
using Microsoft.AspNetCore.Components;
using Microsoft.AspNetCore.Components.Authorization;

namespace HR.LeaveManagement.BlazorUI.Pages
{
    public partial class Index
    {
        [Inject] private AuthenticationStateProvider AuthenticationStateProvider { get; set; } = default!;
        [Inject] private ILeaveRequestService LeaveRequestService { get; set; } = default!;
        [Inject] private IPublicHolidayService Holidays { get; set; } = default!;

        private record Balance(string Name, int Remaining, int Total)
        {
            public int Percent => Total == 0 ? 0 : (int)Math.Round(100.0 * Remaining / Total);
        }

        private readonly int currentYear = DateTime.Today.Year;
        private string userName = string.Empty;
        private List<LeaveRequestVM> recentRequests = new();
        private List<Balance> balances = new();
        private int availableLeaveDays;
        private int usedLeaveDays;
        private int pendingRequests;
        private bool isLoading = true;
        private string errorMessage = string.Empty;

        protected override async Task OnInitializedAsync()
        {
            try
            {
                var state = await AuthenticationStateProvider.GetAuthenticationStateAsync();
                userName = state.User?.Identity?.Name ?? string.Empty;

                var model = await LeaveRequestService.GetUserLeaveRequestList();
                recentRequests = model.LeaveRequests;
                await Holidays.Load(recentRequests.SelectMany(r => new[] { r.StartDate.Year, r.EndDate.Year }));

                // Approved, not cancelled requests starting this year: the days already taken.
                var taken = recentRequests
                    .Where(r => r.Approved == true && !r.Cancelled && r.StartDate.Year == currentYear)
                    .ToList();

                usedLeaveDays = taken.Sum(r => Holidays.WorkingDays(r.StartDate.Date, r.EndDate.Date));
                pendingRequests = recentRequests.Count(r => r.Approved == null && !r.Cancelled);

                // Allocations hold the days left, because approval deducts from them.
                var thisYear = model.leaveAllocations.Where(a => a.Period == currentYear).ToList();
                availableLeaveDays = thisYear.Sum(a => a.NumberOfDays);
                balances = thisYear
                    .Select(a =>
                    {
                        var used = taken.Where(r => r.LeaveTypeId == a.LeaveTypeId || r.LeaveType?.Id == a.LeaveTypeId)
                                        .Sum(r => Holidays.WorkingDays(r.StartDate.Date, r.EndDate.Date));
                        return new Balance(string.IsNullOrEmpty(a.LeaveTypeName) ? "Leave" : a.LeaveTypeName, a.NumberOfDays, a.NumberOfDays + used);
                    })
                    .OrderBy(b => b.Name)
                    .ToList();
            }
            catch (Exception)
            {
                errorMessage = "We couldn't load your leave data. Check that the API is running and try again.";
            }
            finally
            {
                isLoading = false;
            }
        }
    }
}

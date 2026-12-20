using HR.LeaveManagement.BlazorUI.Contracts;
using HR.LeaveManagement.BlazorUI.Models;
using HR.LeaveManagement.BlazorUI.Models.LeaveAllocations;
using Microsoft.AspNetCore.Components;
using Microsoft.JSInterop;

namespace HR.LeaveManagement.BlazorUI.Pages.LeaveAllocations
{
    public partial class Index
    {
        [Inject] IJSRuntime JS { get; set; } = default!;
        [Inject] private ILeaveAllocationService LeaveAllocationService { get; set; } = default!;
        [Inject] private IEmployeeService EmployeeService { get; set; } = default!;
        [Inject] private NavigationManager NavigationManager { get; set; } = default!;

        private List<LeaveAllocationDto> leaveAllocations = new();
        private Dictionary<string, EmployeeVM> employees = new();
        private List<int> years = new();
        private int yearFilter = DateTime.Today.Year;
        private string searchTerm = string.Empty;
        private bool isLoading = true;
        private int? deletingId;
        private string message = string.Empty;
        private bool messageIsError;

        private IEnumerable<LeaveAllocationDto> Filtered => leaveAllocations
            .Where(a => yearFilter == 0 || a.Period == yearFilter)
            .Where(a => string.IsNullOrWhiteSpace(searchTerm)
                     || (a.LeaveTypeName ?? "").Contains(searchTerm, StringComparison.OrdinalIgnoreCase)
                     || (EmployeeFor(a.EmployeeId)?.FullName ?? "").Contains(searchTerm, StringComparison.OrdinalIgnoreCase)
                     || (EmployeeFor(a.EmployeeId)?.Email ?? "").Contains(searchTerm, StringComparison.OrdinalIgnoreCase))
            .OrderBy(a => EmployeeFor(a.EmployeeId)?.FullName)
            .ThenBy(a => a.LeaveTypeName);

        private EmployeeVM? EmployeeFor(string employeeId) =>
            employeeId != null && employees.TryGetValue(employeeId, out var e) ? e : null;

        protected override async Task OnInitializedAsync()
        {
            try
            {
                var employeeTask = EmployeeService.GetEmployeesWithRoles();
                await LoadAllocationsAsync();
                employees = (await employeeTask).ToDictionary(e => e.Id);
            }
            catch (Exception)
            {
                ShowMessage("We couldn't load the allocations. Check that the API is running.", true);
            }
            finally
            {
                isLoading = false;
            }
        }

        private async Task LoadAllocationsAsync()
        {
            leaveAllocations = await LeaveAllocationService.GetLeaveAllocations();
            years = leaveAllocations.Select(a => a.Period).Append(DateTime.Today.Year).Distinct().OrderByDescending(y => y).ToList();
        }

        private void CreateAllocation() => NavigationManager.NavigateTo("/leaveallocations/create");

        private async Task DeleteAllocation(int id)
        {
            if (!await JS.InvokeAsync<bool>("confirm", "Delete this allocation? The employee will no longer be able to request this leave for that year."))
            {
                return;
            }

            deletingId = id;
            var response = await LeaveAllocationService.DeleteLeaveAllocation(id);
            deletingId = null;

            if (response.Success)
            {
                leaveAllocations.RemoveAll(a => a.Id == id);
                ShowMessage("Allocation deleted.", false);
            }
            else
            {
                ShowMessage(response.Message, true);
            }
        }

        private void ShowMessage(string text, bool isError)
        {
            message = text;
            messageIsError = isError;
        }
    }
}

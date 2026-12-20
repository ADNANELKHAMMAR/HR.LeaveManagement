using HR.LeaveManagement.BlazorUI.Contracts;
using HR.LeaveManagement.BlazorUI.Models.LeaveAllocations;
using HR.LeaveManagement.BlazorUI.Models.LeaveTypes;
using Microsoft.AspNetCore.Components;

namespace HR.LeaveManagement.BlazorUI.Pages.LeaveAllocations
{
    public partial class CreateAllocation
    {
        [Inject] private ILeaveAllocationService LeaveAllocationService { get; set; } = default!;
        [Inject] private IEmployeeService EmployeeService { get; set; } = default!;
        [Inject] private ILeaveTypeService LeaveTypeService { get; set; } = default!;
        [Inject] private NavigationManager NavigationManager { get; set; } = default!;

        private string activeTab = "individual";
        private bool isLoading = true;
        private bool isCreating;
        private string errorMessage = string.Empty;
        private string successMessage = string.Empty;

        // One employee
        private IndividualAllocationDto individualAllocation = new() { Period = DateTime.Today.Year };

        // Several employees
        private BulkAllocationDto bulkAllocation = new() { Period = DateTime.Today.Year };
        private int bulkDays = 1;
        private string employeeSearchTerm = string.Empty;
        private string roleFilter = string.Empty;
        private bool selectAllEmployees;
        private int selectedEmployeeCount;

        private List<EmployeeRow> employees = new();
        private List<EmployeeRow> filteredEmployees = new();
        private List<LeaveTypeVM> leaveTypes = new();
        private List<string> availableRoles = new();

        protected override async Task OnInitializedAsync()
        {
            try
            {
                var allUsers = await EmployeeService.GetEmployeesWithRoles();
                employees = allUsers.Select(u => new EmployeeRow
                {
                    Id = u.Id,
                    FullName = u.FullName,
                    Initials = u.Initials,
                    Email = u.Email,
                    Role = string.IsNullOrEmpty(u.Role) ? "Employee" : u.Role
                })
                .OrderBy(e => e.FullName)
                .ToList();

                filteredEmployees = new List<EmployeeRow>(employees);
                availableRoles = employees.Select(e => e.Role).Distinct().OrderBy(r => r).ToList();
                leaveTypes = await LeaveTypeService.GetLeaveTypes();
            }
            catch (Exception)
            {
                errorMessage = "We couldn't load employees and leave types. Check that the API is running and that you're signed in as an administrator.";
            }
            finally
            {
                isLoading = false;
            }
        }

        private void SetActiveTab(string tab)
        {
            activeTab = tab;
            errorMessage = string.Empty;
            successMessage = string.Empty;
        }

        private void SetRoleFilter(string role)
        {
            roleFilter = role;
            FilterEmployees();
        }

        private void FilterEmployees()
        {
            filteredEmployees = employees.Where(e =>
                (string.IsNullOrWhiteSpace(employeeSearchTerm) ||
                 e.FullName.Contains(employeeSearchTerm, StringComparison.OrdinalIgnoreCase) ||
                 e.Email.Contains(employeeSearchTerm, StringComparison.OrdinalIgnoreCase)) &&
                (roleFilter == string.Empty || e.Role == roleFilter)
            ).ToList();

            UpdateSelectedCount();
        }

        // Picking a leave type pre-fills everyone's days with its default.
        private void OnBulkLeaveTypeChanged(ChangeEventArgs e)
        {
            bulkAllocation.LeaveTypeId = int.TryParse(e.Value?.ToString(), out var id) ? id : 0;
            var leaveType = leaveTypes.FirstOrDefault(l => l.Id == bulkAllocation.LeaveTypeId);
            if (leaveType != null && leaveType.DefaultDays > 0)
            {
                bulkDays = leaveType.DefaultDays;
                employees.ForEach(emp => emp.Days = leaveType.DefaultDays);
            }
        }

        private void ApplyDaysToSelected()
        {
            foreach (var emp in employees.Where(e => e.IsSelected))
            {
                emp.Days = bulkDays;
            }
        }

        private void ToggleSelectAllEmployees(bool selected)
        {
            foreach (var emp in filteredEmployees)
            {
                emp.IsSelected = selected;
            }
            UpdateSelectedCount();
        }

        // Counts every selected employee, including ones hidden by the current filter,
        // because those are sent too.
        private void UpdateSelectedCount()
        {
            selectedEmployeeCount = employees.Count(e => e.IsSelected);
            selectAllEmployees = filteredEmployees.Count > 0 && filteredEmployees.All(e => e.IsSelected);
        }

        private async Task CreateIndividualAllocation()
        {
            errorMessage = ValidateIndividualAllocation();
            successMessage = string.Empty;
            if (!string.IsNullOrEmpty(errorMessage))
            {
                return;
            }

            isCreating = true;
            var result = await LeaveAllocationService.CreateLeaveAllocation(individualAllocation);
            isCreating = false;

            if (!result.Success)
            {
                errorMessage = result.Message ?? "The allocation could not be created.";
                return;
            }

            NavigationManager.NavigateTo("/leaveallocations");
        }

        private async Task CreateBulkAllocation()
        {
            errorMessage = string.Empty;
            successMessage = string.Empty;

            var selected = employees.Where(e => e.IsSelected).ToList();
            if (selected.Count == 0)
            {
                errorMessage = "Select at least one employee.";
                return;
            }
            if (bulkAllocation.LeaveTypeId == 0)
            {
                errorMessage = "Choose a leave type.";
                return;
            }
            if (bulkAllocation.Period < 2000 || bulkAllocation.Period > 2100)
            {
                errorMessage = "Enter a valid year.";
                return;
            }
            if (selected.Any(e => e.Days < 1 || e.Days > 365))
            {
                errorMessage = "Each selected employee needs between 1 and 365 days.";
                return;
            }

            isCreating = true;
            var result = await LeaveAllocationService.CreateBulkLeaveAllocations(selected
                .Select(e => new IndividualAllocationDto
                {
                    EmployeeId = e.Id,
                    LeaveTypeId = bulkAllocation.LeaveTypeId,
                    NumberOfDays = e.Days,
                    Period = bulkAllocation.Period
                })
                .ToList());
            isCreating = false;

            if (!result.Success)
            {
                errorMessage = result.Message ?? "The allocations could not be created.";
                return;
            }

            successMessage = result.Message;
            employees.ForEach(e => e.IsSelected = false);
            UpdateSelectedCount();
        }

        private string ValidateIndividualAllocation()
        {
            if (string.IsNullOrEmpty(individualAllocation.EmployeeId)) return "Choose an employee.";
            if (individualAllocation.LeaveTypeId == 0) return "Choose a leave type.";
            if (individualAllocation.NumberOfDays < 1 || individualAllocation.NumberOfDays > 365) return "Number of days must be between 1 and 365.";
            if (individualAllocation.Period < 2000 || individualAllocation.Period > 2100) return "Enter a valid year.";
            return string.Empty;
        }

        private void Cancel() => NavigationManager.NavigateTo("/leaveallocations");

        private class BulkAllocationDto
        {
            public int LeaveTypeId { get; set; }
            public int Period { get; set; }
        }

        private class EmployeeRow
        {
            public string Id { get; set; } = string.Empty;
            public string FullName { get; set; } = string.Empty;
            public string Initials { get; set; } = string.Empty;
            public string Email { get; set; } = string.Empty;
            public string Role { get; set; } = string.Empty;
            public bool IsSelected { get; set; }
            public int Days { get; set; } = 1;
        }
    }
}

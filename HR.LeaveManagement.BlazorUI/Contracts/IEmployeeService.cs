using HR.LeaveManagement.BlazorUI.Models;

namespace HR.LeaveManagement.BlazorUI.Contracts
{
    public interface IEmployeeService
    {
        Task<List<EmployeeVM>> GetEmployeesWithRoles();
    }
}

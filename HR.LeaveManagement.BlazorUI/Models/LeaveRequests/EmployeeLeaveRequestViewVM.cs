using HR.LeaveManagement.BlazorUI.Models.LeaveAllocations;

namespace HR.LeaveManagement.BlazorUI.Models.LeaveRequests
{
    public class EmployeeLeaveRequestViewVM
    {
        public List<LeaveRequestVM> LeaveRequests { get; set; } = new();
        public List<leaveAllocationVM> leaveAllocations { get; set; } = new();
    }
}

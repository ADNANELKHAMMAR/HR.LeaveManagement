namespace HR.LeaveManagement.BlazorUI.Models.LeaveAllocations
{
    public class LeaveAllocationDto
    {
        public int Id { get; set; }
        public string EmployeeId { get; set; } = string.Empty;
        public int LeaveTypeId { get; set; }
        public string LeaveTypeName { get; set; } = string.Empty;
        public int NumberOfDays { get; set; }
        public int Period { get; set; }
    }
}

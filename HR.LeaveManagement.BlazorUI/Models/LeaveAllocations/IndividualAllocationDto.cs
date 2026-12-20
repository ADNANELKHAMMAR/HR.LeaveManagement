namespace HR.LeaveManagement.BlazorUI.Models.LeaveAllocations
{
    public class IndividualAllocationDto
    {
        public string EmployeeId { get; set; } = string.Empty;
        public int LeaveTypeId { get; set; }
        public int NumberOfDays { get; set; } = 1;
        public int Period { get; set; }
    }
}
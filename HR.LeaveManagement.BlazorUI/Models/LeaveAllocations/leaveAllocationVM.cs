namespace HR.LeaveManagement.BlazorUI.Models.LeaveAllocations
{
    public class leaveAllocationVM
    {
        public int Id { get; set; }
        public int NumberOfDays { get; set; }
        public int LeaveTypeId { get; set; }
        public string LeaveTypeName { get; set; } = string.Empty;
        public int Period { get; set; }
    }
}

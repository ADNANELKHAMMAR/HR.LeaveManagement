
using HR.LeaveManagement.Domain.Common;

namespace HR.LeaveManagement.Domain
{
    public class LeaveRequest :BaseEntity
    {
        //[ForeignKey("RequestingEmployeeId")]
        //public Employee RequestingEmployee { get; set; }
        //public string RequestingEmployeeId { get; set; }
        public DateTime StartDate { get; set; }
        public DateTime EndDate { get; set; }
        //[ForeignKey("LeaveTypeId")]
        public LeaveType? LeaveType { get; set; }
        public int LeaveTypeId { get; set; }
        public DateTime DateRequested { get; set; }
        public string? RequestComments { get; set; }
        //public DateTime? DateActioned { get; set; } 
        public bool? Approved { get; set; }
        public bool Cancelled { get; set; }
        // Working days taken from the allocation when the request was approved. Kept so that
        // cancelling gives back exactly that, even if the public holidays change in between.
        public int? NumberOfDays { get; set; }
        public string RequestingEmployeeId { get; set; } = string.Empty;
        //[ForeignKey("ApprovedById")]
        ////public Employee ApprovedBy { get; set; }
        //public string ApprovedById { get; set; }
    }
}

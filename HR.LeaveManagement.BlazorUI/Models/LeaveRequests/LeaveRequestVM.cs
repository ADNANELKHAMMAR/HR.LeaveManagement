using HR.LeaveManagement.BlazorUI.Models.LeaveTypes;
using System.ComponentModel.DataAnnotations;

namespace HR.LeaveManagement.BlazorUI.Models.LeaveRequests
{
    public class LeaveRequestVM
    {
        //[ForeignKey("RequestingEmployeeId")]
        ////public Employee RequestingEmployee { get; set; }
        //public string RequestingEmployeeId { get; set; }
        //
        //
        ////[ForeignKey("LeaveTypeId")]
        //public LeaveType LeaveType { get; set; }
        //
        public int Id { get; set; }
        [Display(Name = "Date Requested")]
        public DateTimeOffset DateRequested { get; set; }
        [Display(Name = "Date Actioned")]
        public DateTime? DateActioned { get; set; }
        [Display(Name = "Approval State")]
        public bool? Approved { get; set; }
        public bool Cancelled { get; set; }
        public LeaveTypeVM LeaveType { get; set; } = new();
        public EmployeeVM Employee { get; set; } = new();
        [Display(Name = "start Date")]
        [Required]
        public DateTimeOffset StartDate { get; set; }
        [Display(Name = "End Date")]
        [Required]
        public DateTimeOffset EndDate { get; set; }
        [Display(Name = "Leave Type")]
        [Range(1, 100, ErrorMessage = "Please select a leave type.")]
        public int LeaveTypeId { get; set; }
        [Display(Name = "Comments")]
        [MaxLength(300)]
        public string? RequestComments { get; set; }

        //[ForeignKey("ApprovedById")]
        ////public Employee ApprovedBy { get; set; }
        //public string ApprovedById { get; set; }
    }
}

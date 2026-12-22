using HR.LeaveManagement.Domain.Common;
using HR.LeaveManagement.Domain.Exceptions;

namespace HR.LeaveManagement.Domain
{
    public class LeaveRequest : BaseEntity
    {
        public DateTime StartDate { get; set; }
        public DateTime EndDate { get; set; }
        public LeaveType? LeaveType { get; set; }
        public int LeaveTypeId { get; set; }
        public DateTime DateRequested { get; set; }
        public string? RequestComments { get; set; }
        // null = pending, true = approved, false = rejected.
        public bool? Approved { get; set; }
        public bool Cancelled { get; set; }
        // Working days taken from the allocation when the request was approved. Kept so that
        // cancelling gives back exactly that, even if the public holidays change in between.
        public int? NumberOfDays { get; set; }
        public string RequestingEmployeeId { get; set; } = string.Empty;

        public bool IsPending => !Cancelled && Approved == null;

        public bool IsOwnedBy(string? employeeId) =>
            !string.IsNullOrEmpty(employeeId) && RequestingEmployeeId == employeeId;

        // Approve and remember how many working days were taken from the allocation.
        public void Approve(int numberOfDays)
        {
            EnsureNotCancelled("approved");
            if (Approved == true)
            {
                throw new DomainException("This leave request is already approved.");
            }
            if (numberOfDays < 0)
            {
                throw new DomainException("The number of days cannot be negative.");
            }
            Approved = true;
            NumberOfDays = numberOfDays;
        }

        // Reject. If the request was approved, the caller gives back the days it had taken
        // (see DaysToGiveBack) before calling this.
        public void Reject()
        {
            EnsureNotCancelled("rejected");
            Approved = false;
            NumberOfDays = null;
        }

        public void Cancel()
        {
            if (Cancelled)
            {
                throw new DomainException("This leave request is already cancelled.");
            }
            Cancelled = true;
        }

        // Days to return to the allocation when an approved request is rejected or cancelled.
        // Null when the request was approved before NumberOfDays was stored: count again then.
        public int? DaysToGiveBack => Approved == true ? NumberOfDays : 0;

        public void ChangeDetails(DateTime startDate, DateTime endDate, int leaveTypeId, string? comments)
        {
            // An approved or rejected request is already settled against the allocation:
            // changing its dates would leave the balance wrong.
            if (!IsPending)
            {
                throw new DomainException("Only pending leave requests can be changed.");
            }
            if (endDate < startDate)
            {
                throw new DomainException("The end date must be on or after the start date.");
            }
            StartDate = startDate;
            EndDate = endDate;
            LeaveTypeId = leaveTypeId;
            RequestComments = comments;
        }

        private void EnsureNotCancelled(string action)
        {
            if (Cancelled)
            {
                throw new DomainException($"A cancelled leave request cannot be {action}.");
            }
        }
    }
}

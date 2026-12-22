using HR.LeaveManagement.Domain.Common;
using HR.LeaveManagement.Domain.Exceptions;

namespace HR.LeaveManagement.Domain
{
    public class LeaveAllocation : BaseEntity
    {
        // Days still available.
        public int NumberOfDays { get; set; }
        public string EmployeeId { get; set; } = string.Empty;
        public LeaveType? LeaveType { get; set; }
        public int LeaveTypeId { get; set; }
        public int Period { get; set; }

        public bool HasEnoughDays(int days) => days <= NumberOfDays;

        public void Deduct(int days)
        {
            if (days < 0)
            {
                throw new DomainException("The number of days cannot be negative.");
            }
            if (!HasEnoughDays(days))
            {
                throw new DomainException("The employee does not have enough days left for this request.");
            }
            NumberOfDays -= days;
        }

        public void GiveBack(int days)
        {
            if (days < 0)
            {
                throw new DomainException("The number of days cannot be negative.");
            }
            NumberOfDays += days;
        }
    }
}

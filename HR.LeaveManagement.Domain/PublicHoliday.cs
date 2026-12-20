using HR.LeaveManagement.Domain.Common;

namespace HR.LeaveManagement.Domain
{
    // A day off for everyone. Leave requests don't count it as a working day.
    public class PublicHoliday : BaseEntity
    {
        public DateTime Date { get; set; }
        public string Name { get; set; } = string.Empty;
    }
}

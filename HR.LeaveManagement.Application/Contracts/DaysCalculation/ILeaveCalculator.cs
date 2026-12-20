namespace HR.LeaveManagement.Application.Contracts.DaysCalculation
{
    public interface ILeaveCalculator
    {
        // Working days from StartDate to EndDate, both included: weekends and public holidays don't count.
        Task<int> GetNetLeaveDaysAsync(DateTime StartDate, DateTime EndDate);
    }
}

using HR.LeaveManagement.Application.Contracts.Persistence;

namespace HR.LeaveManagement.Application.Contracts.DaysCalculation
{
    /// <summary>
    /// Counts working days: weekends and the public holidays admins set (stored in the database) don't count.
    /// </summary>
    public class SimpleLeaveCalculator : ILeaveCalculator
    {
        private readonly IPublicHolidayRepository _holidays;

        public SimpleLeaveCalculator(IPublicHolidayRepository holidays)
        {
            _holidays = holidays;
        }

        public async Task<int> GetNetLeaveDaysAsync(DateTime startDate, DateTime endDate)
        {
            if (endDate.Date < startDate.Date)
            {
                return 0;
            }

            var holidays = (await _holidays.GetDatesBetweenAsync(startDate, endDate))
                .Select(d => d.Date)
                .ToHashSet();

            var workingDays = 0;
            for (var day = startDate.Date; day <= endDate.Date; day = day.AddDays(1))
            {
                var weekend = day.DayOfWeek == DayOfWeek.Saturday || day.DayOfWeek == DayOfWeek.Sunday;
                if (!weekend && !holidays.Contains(day))
                {
                    workingDays++;
                }
            }
            return workingDays;
        }
    }
}

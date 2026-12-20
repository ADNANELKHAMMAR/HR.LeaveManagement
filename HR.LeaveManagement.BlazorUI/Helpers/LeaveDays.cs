namespace HR.LeaveManagement.BlazorUI.Helpers
{
    public static class LeaveDays
    {
        public static bool IsWeekend(DateTime day) =>
            day.DayOfWeek == DayOfWeek.Saturday || day.DayOfWeek == DayOfWeek.Sunday;

        // Working days between two dates, both included: weekends and the given holidays don't count.
        // The API counts the same way when it checks and approves a request.
        public static int WorkingDays(DateTime start, DateTime end, ISet<DateTime>? holidays = null)
        {
            if (end.Date < start.Date)
            {
                return 0;
            }

            var count = 0;
            for (var day = start.Date; day <= end.Date; day = day.AddDays(1))
            {
                if (!IsWeekend(day) && (holidays == null || !holidays.Contains(day)))
                {
                    count++;
                }
            }
            return count;
        }

        public static string FormatRange(DateTimeOffset start, DateTimeOffset end) =>
            start.Date == end.Date
                ? start.ToString("d MMM yyyy")
                : start.Year == end.Year
                    ? $"{start:d MMM} – {end:d MMM yyyy}"
                    : $"{start:d MMM yyyy} – {end:d MMM yyyy}";
    }
}

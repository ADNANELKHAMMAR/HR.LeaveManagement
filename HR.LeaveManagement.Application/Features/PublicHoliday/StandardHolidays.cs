namespace HR.LeaveManagement.Application.Features.PublicHoliday
{
    // The French public holidays for a year: the starting point an admin can load and then edit.
    public static class StandardHolidays
    {
        public static List<(DateTime Date, string Name)> ForYear(int year)
        {
            var easter = EasterSunday(year);
            return new List<(DateTime, string)>
            {
                (new DateTime(year, 1, 1), "New Year's Day"),
                (easter.AddDays(1), "Easter Monday"),
                (new DateTime(year, 5, 1), "Labour Day"),
                (new DateTime(year, 5, 8), "Victory in Europe Day"),
                (easter.AddDays(39), "Ascension Day"),
                (easter.AddDays(50), "Whit Monday"),
                (new DateTime(year, 7, 14), "Bastille Day"),
                (new DateTime(year, 8, 15), "Assumption Day"),
                (new DateTime(year, 11, 1), "All Saints' Day"),
                (new DateTime(year, 11, 11), "Armistice Day"),
                (new DateTime(year, 12, 25), "Christmas Day"),
            }.OrderBy(h => h.Item1).ToList();
        }

        // Anonymous Gregorian algorithm (Meeus/Jones/Butcher).
        public static DateTime EasterSunday(int year)
        {
            int a = year % 19, b = year / 100, c = year % 100, d = b / 4, e = b % 4;
            int f = (b + 8) / 25, g = (b - f + 1) / 3, h = (19 * a + b - d - g + 15) % 30;
            int i = c / 4, k = c % 4, l = (32 + 2 * e + 2 * i - h - k) % 7;
            int m = (a + 11 * h + 22 * l) / 451;
            int month = (h + l - 7 * m + 114) / 31, day = ((h + l - 7 * m + 114) % 31) + 1;
            return new DateTime(year, month, day);
        }
    }
}

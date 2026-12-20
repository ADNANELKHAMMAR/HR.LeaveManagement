using HR.LeaveManagement.Application.Contracts;
using MediatR;

namespace HR.LeaveManagement.Application.Features.PublicHoliday.Commands.SetYearHolidays
{
    // Saves the full list of public holidays for one year, replacing what was there.
    public class SetYearHolidaysCommand : IRequest<int>, ICommande
    {
        public int Year { get; set; }
        public List<HolidayItem> Holidays { get; set; } = new();
    }

    public class HolidayItem
    {
        public DateTime Date { get; set; }
        public string Name { get; set; } = string.Empty;
    }
}

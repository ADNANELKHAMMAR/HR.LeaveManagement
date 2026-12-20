using HR.LeaveManagement.BlazorUI.Models;
using HR.LeaveManagement.BlazorUI.Services.Base;

namespace HR.LeaveManagement.BlazorUI.Contracts
{
    public interface IPublicHolidayService
    {
        Task<List<PublicHolidayVM>> GetYear(int year);
        Task<List<PublicHolidayVM>> GetStandard(int year);
        Task<Response<int>> SaveYear(int year, List<PublicHolidayVM> holidays);

        // Loads (and caches) the holidays of these years, so WorkingDays can count with them.
        Task Load(IEnumerable<int> years);

        // Weekdays from start to end, both included, minus the loaded public holidays.
        int WorkingDays(DateTime start, DateTime end);

        // The loaded holidays from start to end, both included.
        List<PublicHolidayVM> HolidaysBetween(DateTime start, DateTime end);
    }
}

using HR.LeaveManagement.Domain;

namespace HR.LeaveManagement.Application.Contracts.Persistence
{
    public interface IPublicHolidayRepository : IGenericRepository<PublicHoliday>
    {
        Task<List<PublicHoliday>> GetByYearAsync(int year);

        // Holiday dates from 'from' to 'to', both included.
        Task<List<DateTime>> GetDatesBetweenAsync(DateTime from, DateTime to);

        // Replaces every holiday of the year with the given list (saved by the unit of work).
        Task ReplaceYearAsync(int year, IEnumerable<PublicHoliday> holidays);
    }
}

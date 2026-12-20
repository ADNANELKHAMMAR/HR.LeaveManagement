using HR.LeaveManagement.Application.Contracts.Persistence;
using HR.LeaveManagement.Domain;
using Microsoft.EntityFrameworkCore;

namespace HR.LeaveManagement.Persistence.Repositories
{
    public class PublicHolidayRepository : GenericRepository<PublicHoliday>, IPublicHolidayRepository
    {
        public PublicHolidayRepository(HRLeaveManagementDbContext dbContext) : base(dbContext)
        {
        }

        public async Task<List<PublicHoliday>> GetByYearAsync(int year)
        {
            return await _dbContext.publicHolidays.AsNoTracking()
                .Where(h => h.Date.Year == year)
                .OrderBy(h => h.Date)
                .ToListAsync();
        }

        public async Task<List<DateTime>> GetDatesBetweenAsync(DateTime from, DateTime to)
        {
            return await _dbContext.publicHolidays.AsNoTracking()
                .Where(h => h.Date >= from.Date && h.Date <= to.Date)
                .Select(h => h.Date)
                .ToListAsync();
        }

        public async Task ReplaceYearAsync(int year, IEnumerable<PublicHoliday> holidays)
        {
            // Keep rows whose date stays (only the name may change), remove the rest, add the new ones.
            var existing = await _dbContext.publicHolidays.Where(h => h.Date.Year == year).ToListAsync();
            var wanted = holidays.ToDictionary(h => h.Date.Date);

            foreach (var row in existing)
            {
                if (wanted.Remove(row.Date.Date, out var match))
                {
                    row.Name = match.Name;
                }
                else
                {
                    _dbContext.publicHolidays.Remove(row);
                }
            }

            await _dbContext.publicHolidays.AddRangeAsync(wanted.Values);
        }
    }
}

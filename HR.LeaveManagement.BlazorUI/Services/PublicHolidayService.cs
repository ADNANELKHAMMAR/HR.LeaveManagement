using Blazored.LocalStorage;
using HR.LeaveManagement.BlazorUI.Contracts;
using HR.LeaveManagement.BlazorUI.Helpers;
using HR.LeaveManagement.BlazorUI.Models;
using HR.LeaveManagement.BlazorUI.Services.Base;

namespace HR.LeaveManagement.BlazorUI.Services
{
    public class PublicHolidayService : BaseHttpService, IPublicHolidayService
    {
        // One list per year, kept for the session; cleared for a year when it's saved.
        private readonly Dictionary<int, List<PublicHolidayVM>> _cache = new();

        public PublicHolidayService(IClient client, ILocalStorageService localStorage) : base(client, localStorage)
        {
        }

        public async Task<List<PublicHolidayVM>> GetYear(int year)
        {
            var rows = (await _client.PublicHolidaysAsync(year)).Select(ToVM).OrderBy(h => h.Date).ToList();
            _cache[year] = rows;
            return rows.Select(h => new PublicHolidayVM { Date = h.Date, Name = h.Name }).ToList();
        }

        public async Task<List<PublicHolidayVM>> GetStandard(int year)
        {
            var rows = await _client.StandardPublicHolidaysAsync(year);
            return rows.Select(ToVM).OrderBy(h => h.Date).ToList();
        }

        public async Task<Response<int>> SaveYear(int year, List<PublicHolidayVM> holidays)
        {
            try
            {
                var body = holidays.Select(h => new PublicHolidayDto { Date = h.Date.Date, Name = h.Name.Trim() }).ToList();
                await _client.SavePublicHolidaysAsync(year, body);
                _cache[year] = body.Select(ToVM).OrderBy(h => h.Date).ToList();
                return new Response<int> { Success = true, Data = body.Count };
            }
            catch (ApiException ex)
            {
                return ConvertApiException<int>(ex);
            }
        }

        public async Task Load(IEnumerable<int> years)
        {
            foreach (var year in years.Distinct().Where(y => !_cache.ContainsKey(y)))
            {
                try
                {
                    await GetYear(year);
                }
                catch (Exception)
                {
                    // Not fatal: the count just won't skip holidays for that year.
                    _cache[year] = new List<PublicHolidayVM>();
                }
            }
        }

        public int WorkingDays(DateTime start, DateTime end)
        {
            var holidays = HolidaysBetween(start, end).Select(h => h.Date).ToHashSet();
            return LeaveDays.WorkingDays(start, end, holidays);
        }

        public List<PublicHolidayVM> HolidaysBetween(DateTime start, DateTime end) =>
            _cache.Where(c => c.Key >= start.Year && c.Key <= end.Year)
                  .SelectMany(c => c.Value)
                  .Where(h => h.Date >= start.Date && h.Date <= end.Date)
                  .OrderBy(h => h.Date)
                  .ToList();

        private static PublicHolidayVM ToVM(PublicHolidayDto dto) => new() { Date = dto.Date.Date, Name = dto.Name };
    }
}

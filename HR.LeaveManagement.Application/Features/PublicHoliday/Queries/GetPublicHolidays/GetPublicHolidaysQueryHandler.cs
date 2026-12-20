using HR.LeaveManagement.Application.Contracts.Persistence;
using MediatR;

namespace HR.LeaveManagement.Application.Features.PublicHoliday.Queries.GetPublicHolidays
{
    public class GetPublicHolidaysQueryHandler : IRequestHandler<GetPublicHolidaysQuery, List<PublicHolidayDto>>
    {
        private readonly IPublicHolidayRepository _holidays;

        public GetPublicHolidaysQueryHandler(IPublicHolidayRepository holidays)
        {
            _holidays = holidays;
        }

        public async Task<List<PublicHolidayDto>> Handle(GetPublicHolidaysQuery request, CancellationToken cancellationToken)
        {
            var rows = await _holidays.GetByYearAsync(request.Year);
            return rows.Select(h => new PublicHolidayDto { Id = h.Id, Date = h.Date, Name = h.Name }).ToList();
        }
    }
}

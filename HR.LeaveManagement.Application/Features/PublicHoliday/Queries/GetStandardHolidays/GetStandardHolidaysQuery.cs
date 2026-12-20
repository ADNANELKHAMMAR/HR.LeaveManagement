using HR.LeaveManagement.Application.Features.PublicHoliday.Queries.GetPublicHolidays;
using MediatR;

namespace HR.LeaveManagement.Application.Features.PublicHoliday.Queries.GetStandardHolidays
{
    // The suggested holidays for a year; nothing is saved.
    public record GetStandardHolidaysQuery(int Year) : IRequest<List<PublicHolidayDto>>;

    public class GetStandardHolidaysQueryHandler : IRequestHandler<GetStandardHolidaysQuery, List<PublicHolidayDto>>
    {
        public Task<List<PublicHolidayDto>> Handle(GetStandardHolidaysQuery request, CancellationToken cancellationToken)
        {
            var list = StandardHolidays.ForYear(request.Year)
                .Select(h => new PublicHolidayDto { Date = h.Date, Name = h.Name })
                .ToList();
            return Task.FromResult(list);
        }
    }
}

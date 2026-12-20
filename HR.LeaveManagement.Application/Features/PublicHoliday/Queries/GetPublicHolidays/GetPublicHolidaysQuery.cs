using MediatR;

namespace HR.LeaveManagement.Application.Features.PublicHoliday.Queries.GetPublicHolidays
{
    public record GetPublicHolidaysQuery(int Year) : IRequest<List<PublicHolidayDto>>;
}

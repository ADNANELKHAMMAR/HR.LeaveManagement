using HR.LeaveManagement.Application.Contracts.Persistence;
using MediatR;

namespace HR.LeaveManagement.Application.Features.PublicHoliday.Commands.SetYearHolidays
{
    public class SetYearHolidaysCommandHandler : IRequestHandler<SetYearHolidaysCommand, int>
    {
        private readonly IPublicHolidayRepository _holidays;

        public SetYearHolidaysCommandHandler(IPublicHolidayRepository holidays)
        {
            _holidays = holidays;
        }

        // Validation runs in the pipeline; the TransactionBehavior saves the changes.
        public async Task<int> Handle(SetYearHolidaysCommand request, CancellationToken cancellationToken)
        {
            var rows = request.Holidays.Select(h => new Domain.PublicHoliday
            {
                Date = h.Date.Date,
                Name = h.Name.Trim()
            });
            await _holidays.ReplaceYearAsync(request.Year, rows);
            return request.Holidays.Count;
        }
    }
}

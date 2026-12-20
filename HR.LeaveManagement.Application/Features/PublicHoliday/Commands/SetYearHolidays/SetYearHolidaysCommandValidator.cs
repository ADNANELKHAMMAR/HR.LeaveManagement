using FluentValidation;

namespace HR.LeaveManagement.Application.Features.PublicHoliday.Commands.SetYearHolidays
{
    public class SetYearHolidaysCommandValidator : AbstractValidator<SetYearHolidaysCommand>
    {
        public SetYearHolidaysCommandValidator()
        {
            RuleFor(c => c.Year).InclusiveBetween(2000, 2100).WithMessage("Choose a year between 2000 and 2100.");
            RuleFor(c => c.Holidays).NotNull()
                .Must(h => h.Count <= 60).WithMessage("A year can have at most 60 public holidays.")
                .Must(h => h.Select(x => x.Date.Date).Distinct().Count() == h.Count)
                .WithMessage("Two holidays are on the same day. Keep only one per day.");

            RuleForEach(c => c.Holidays).ChildRules(h =>
            {
                h.RuleFor(x => x.Name).NotEmpty().WithMessage("Every holiday needs a name.")
                                      .MaximumLength(100).WithMessage("Holiday names can be at most 100 characters.");
            });
            RuleForEach(c => c.Holidays)
                .Must((c, h) => h.Date.Year == c.Year)
                .WithMessage((c, h) => $"{h.Date:d MMM yyyy} is not in {c.Year}.");
        }
    }
}

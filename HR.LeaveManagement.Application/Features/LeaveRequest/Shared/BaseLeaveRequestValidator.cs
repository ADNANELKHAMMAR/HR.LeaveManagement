using FluentValidation;
using HR.LeaveManagement.Application.Contracts.Persistence;
using System;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HR.LeaveManagement.Application.Features.LeaveRequest.Shared
{
    public class BaseLeaveRequestValidator : AbstractValidator<BaseLeaveRequest>
    {
        private readonly ILeaveTypeRepository _leaveType;

        public BaseLeaveRequestValidator(ILeaveTypeRepository leaveType)
        {
            this._leaveType = leaveType;
            // A one-day leave has the same start and end date, so equal dates are allowed.
            RuleFor(p => p.EndDate).Must((request, endDate) => endDate.Date >= request.StartDate.Date)
                                   .WithMessage("The last day must be on or after the first day.");
            RuleFor(p => p.LeaveTypeId).NotNull()
                                   .GreaterThan(0)
                                   .MustAsync(LeaveTypeMustExist)
                                   .WithMessage("{PropertyName} Does not exist");

        }

        private async Task<bool> LeaveTypeMustExist(int LeaveTypeId, CancellationToken token)
        {
            var leave = await _leaveType.GetByIdAsync(LeaveTypeId);
            return leave != null;
        }
    }
}

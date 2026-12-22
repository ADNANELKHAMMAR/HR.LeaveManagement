using AutoMapper;
using HR.LeaveManagement.Application.Contracts;
using HR.LeaveManagement.Application.Contracts.DaysCalculation;
using HR.LeaveManagement.Application.Features.LeaveRequest.Shared;
using HR.LeaveManagement.Application.Contracts.Persistence;
using HR.LeaveManagement.Application.Exceptions;
using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HR.LeaveManagement.Application.Features.LeaveRequest.Commands.ChangeLeaveRequestApprovalCommand
{
    public class ChangeLeaveRequestApprovalCommandHandler :
        IRequestHandler<ChangeLeaveRequestApprovalCommand, Unit>
    {
        private readonly ILeaveRequestRepository _leaveRequestRepository;
        private readonly ILeaveRequestNotifier _notifier;
        private readonly ILeaveAllocationRepository _leaveAllocationRepository;
        private readonly IMapper _mapper;
        private readonly ILeaveCalculator _leaveCalculator;

        public ChangeLeaveRequestApprovalCommandHandler(ILeaveRequestRepository requestRepository,
                                                ILeaveRequestNotifier notifier,
                                                IMapper mapper,
                                                ILeaveAllocationRepository leaveAllocationRepository,
                                                ILeaveCalculator leaveCalculator)
        {
            _leaveCalculator = leaveCalculator;
            _leaveRequestRepository = requestRepository;
            _notifier = notifier;
            this._mapper = mapper;
            _leaveAllocationRepository = leaveAllocationRepository;
        }
        public async Task<Unit> Handle(ChangeLeaveRequestApprovalCommand request, CancellationToken cancellationToken)
        {
            var leaveRequest = await _leaveRequestRepository.GetByIdAsync(request.Id);
            if (leaveRequest == null)
            {
                throw new NotFoundException(nameof(leaveRequest), request.Id);
            }
            if (leaveRequest.Cancelled)
            {
                throw new BadRequestException("A cancelled leave request cannot be approved or rejected.");
            }

            var wasApproved = leaveRequest.Approved == true;

            // The balance changes only when the approval state actually changes,
            // using the same working-day count and allocation year as the validator.
            if (request.Approved && !wasApproved)
            {
                var allocation = await GetAllocationAsync(leaveRequest);
                var days = await _leaveCalculator.GetNetLeaveDaysAsync(leaveRequest.StartDate, leaveRequest.EndDate);
                allocation.Deduct(days);
                leaveRequest.Approve(days);
                await _leaveAllocationRepository.UpdateAsync(allocation);
            }
            else if (!request.Approved)
            {
                if (wasApproved)
                {
                    // Un-approving: give back what approval took (older requests didn't store it, so count again).
                    var allocation = await GetAllocationAsync(leaveRequest);
                    var days = leaveRequest.DaysToGiveBack
                        ?? await _leaveCalculator.GetNetLeaveDaysAsync(leaveRequest.StartDate, leaveRequest.EndDate);
                    allocation.GiveBack(days);
                    await _leaveAllocationRepository.UpdateAsync(allocation);
                }
                leaveRequest.Reject();
            }

            await _leaveRequestRepository.UpdateAsync(leaveRequest);
            await _notifier.NotifyEmployeeAsync(leaveRequest, "Leave Request Approval updated",
                $"Your leave Request Approval for {leaveRequest.StartDate:D} to {leaveRequest.EndDate:D} has been updated successfully");
            return Unit.Value;
        }

        private async Task<Domain.LeaveAllocation> GetAllocationAsync(Domain.LeaveRequest leaveRequest)
        {
            var allocation = await _leaveAllocationRepository.GetUserAllocationThisYear(
                leaveRequest.RequestingEmployeeId, leaveRequest.LeaveTypeId, leaveRequest.StartDate.Year);
            if (allocation == null)
            {
                throw new BadRequestException("The employee has no allocation for this leave type and year.");
            }
            return allocation;
        }
    }
}

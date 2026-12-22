using AutoMapper;
using HR.LeaveManagement.Application.Contracts;
using HR.LeaveManagement.Application.Contracts.DaysCalculation;
using HR.LeaveManagement.Application.Features.LeaveRequest.Shared;
using HR.LeaveManagement.Application.Contracts.Identity;
using HR.LeaveManagement.Application.Contracts.Logging;
using HR.LeaveManagement.Application.Contracts.Persistence;
using HR.LeaveManagement.Application.Exceptions;
using HR.LeaveManagement.Application.Features.LeaveRequest.Commands.CreateLeaveRequestCommand;
using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HR.LeaveManagement.Application.Features.LeaveRequest.Commands.CancelLeaveRequestCommand
{
    public class CancelLeaveRequestCommandHandler :
        IRequestHandler<CancelLeaveRequestCommand, Unit>
    {
        private readonly ILeaveRequestRepository _leaveRequestRepository;
        private readonly ILeaveRequestNotifier _notifier;
        private readonly ILeaveAllocationRepository _leaveAllocationRepository;
        private readonly ILeaveCalculator _leaveCalculator;
        private readonly IUserService _userService;

        public CancelLeaveRequestCommandHandler(ILeaveRequestRepository requestRepository,
                                                ILeaveRequestNotifier notifier,
                                                ILeaveAllocationRepository leaveAllocationRepository,
                                                ILeaveCalculator leaveCalculator,
                                                IUserService userService)
        {
            _userService = userService;
            _leaveCalculator = leaveCalculator;
            _leaveRequestRepository = requestRepository;
            _notifier = notifier;
            _leaveAllocationRepository = leaveAllocationRepository;
        }
        public async Task<Unit> Handle(CancelLeaveRequestCommand request, CancellationToken cancellationToken)
        {
            var leaveRequest =await _leaveRequestRepository.GetByIdAsync(request.Id);
            if (leaveRequest == null)
            {
                throw new NotFoundException(nameof(leaveRequest), request.Id);
            }
            if (!_userService.IsAdministrator && !leaveRequest.IsOwnedBy(_userService.UserId))
            {
                throw new ForbiddenException("You can only cancel your own leave requests.");
            }
            leaveRequest.Cancel();   // throws if it is already cancelled
            await _leaveRequestRepository.UpdateAsync(leaveRequest);

            // Give the days back only if they were taken when the request was approved.
            if (leaveRequest.Approved == true)
            {
                var allocation = await _leaveAllocationRepository.GetUserAllocationThisYear(
                    leaveRequest.RequestingEmployeeId, leaveRequest.LeaveTypeId, leaveRequest.StartDate.Year);
                if (allocation != null)
                {
                    // What approval took; older requests didn't store it, so count again.
                    allocation.GiveBack(leaveRequest.DaysToGiveBack
                        ?? await _leaveCalculator.GetNetLeaveDaysAsync(leaveRequest.StartDate, leaveRequest.EndDate));
                    await _leaveAllocationRepository.UpdateAsync(allocation);
                }
            }

            await _notifier.NotifyEmployeeAsync(leaveRequest, "Leave Request cancelled",
                $"Your leave Request for {leaveRequest.StartDate:D} to {leaveRequest.EndDate:D} has been cancelled successfully");
            return Unit.Value;
        }
    }
}

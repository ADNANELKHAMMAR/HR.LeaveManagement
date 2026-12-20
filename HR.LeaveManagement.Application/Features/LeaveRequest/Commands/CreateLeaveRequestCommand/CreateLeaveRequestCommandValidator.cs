using FluentValidation;
using HR.LeaveManagement.Application.Contracts.DaysCalculation;
using HR.LeaveManagement.Application.Contracts.Identity;
using HR.LeaveManagement.Application.Contracts.Persistence;
using HR.LeaveManagement.Application.Exceptions;
using HR.LeaveManagement.Application.Features.LeaveRequest.Shared;
using HR.LeaveManagement.Domain;
using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HR.LeaveManagement.Application.Features.LeaveRequest.Commands.CreateLeaveRequestCommand
{
    public class CreateLeaveRequestCommandValidator : AbstractValidator<CreateLeaveRequestCommand>
    {
        private readonly ILeaveTypeRepository _leaveTypeRepository;
        private readonly ILeaveAllocationRepository _allocationRepository;
        private readonly IUserService _userService;
        private readonly ILeaveCalculator _leaveCalculator;
        private readonly ILeaveRequestRepository _leaveRequest;

        public CreateLeaveRequestCommandValidator(ILeaveTypeRepository leaveTypeRepository, ILeaveAllocationRepository leaveAllocation, IUserService userService, ILeaveCalculator leaveCalculator, ILeaveRequestRepository leaveRequest)
        {
            _allocationRepository = leaveAllocation;
            this._leaveTypeRepository = leaveTypeRepository;
            Include(new BaseLeaveRequestValidator(_leaveTypeRepository));
            _userService = userService;
            RuleFor(x => x).MustAsync(verifyAllocations).WithMessage("You don't have any allocations for this leave type.");
            RuleFor(x => x).MustAsync(CompareRequestedDays).WithMessage("You don't have enaugh days for this request");
            RuleFor(x => x).MustAsync(VerifyRequestsOnThatDate).WithMessage("you already have a leaverequest for that period ");
            this._leaveCalculator = leaveCalculator;
            _leaveRequest = leaveRequest;
        }
        private async Task<bool> verifyAllocations(CreateLeaveRequestCommand request, CancellationToken cancellationToken)
        {
            // Same year as CompareRequestedDays: the year the leave starts in.
            var allocation = await _allocationRepository.GetUserAllocationThisYear(_userService.UserId, request.LeaveTypeId, request.StartDate.Year);
            if (allocation == null)
            {
                return false;
            }
            return true;

        }
        private async Task<bool> CompareRequestedDays(CreateLeaveRequestCommand createLeaveRequestCommand, CancellationToken cancellationToken)
        {
            var UserId = _userService.UserId;
            var allocation = await _allocationRepository.GetUserAllocationThisYear(UserId, createLeaveRequestCommand.LeaveTypeId,createLeaveRequestCommand.StartDate.Year);

            // Add null check
            if (allocation == null)
            {
                return false;
            }

            int daysRequested = await _leaveCalculator.GetNetLeaveDaysAsync(createLeaveRequestCommand.StartDate,createLeaveRequestCommand.EndDate);
            if (daysRequested > (allocation.NumberOfDays ))
            {
                return false;
            }
            return true;
        }
        private async Task<bool> VerifyRequestsOnThatDate(CreateLeaveRequestCommand createRequest, CancellationToken token)
        {
            var UserId = _userService.UserId;
            var UserRequests = await _leaveRequest.GetLeaveRequestsWithDetails(UserId);

            if (UserRequests == null)
            {
                return true; 
            }
            // Only requests that are still active can clash: ignore cancelled and rejected ones.
            // Two periods overlap when each one starts before the other ends.
            bool isAny = UserRequests
                .Where(existing => !existing.Cancelled && existing.Approved != false)
                .Any(existing => existing.StartDate.Date <= createRequest.EndDate.Date
                              && existing.EndDate.Date >= createRequest.StartDate.Date);
            return !isAny;
        }
    }
}

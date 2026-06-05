using FluentValidation;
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
    public class CreateLeaveRequestCommandValidator:AbstractValidator<CreateLeaveRequestCommand>
    {
        private readonly ILeaveTypeRepository _leaveTypeRepository;
        private readonly ILeaveAllocationRepository _allocationRepository;
        private readonly IUserService _userService;

        public CreateLeaveRequestCommandValidator(ILeaveTypeRepository leaveTypeRepository, ILeaveAllocationRepository leaveAllocation, IUserService userService)
        {
            _allocationRepository = leaveAllocation;
            this._leaveTypeRepository = leaveTypeRepository;
            Include(new BaseLeaveRequestValidator(_leaveTypeRepository));
            _userService = userService;
            RuleFor(x => x.LeaveTypeId).MustAsync(verifyAllocations).WithMessage("You don't have any allocations for this leave type.");
            RuleFor(x => x).MustAsync(CompareRequestedDays).WithMessage("You don't have enaugh days for this request");
        }
        private async Task<bool> verifyAllocations(int LeaveTypeId,CancellationToken cancellationToken)
        {
            var allocation = await _allocationRepository.GetUserAllocation(_userService.UserId, LeaveTypeId);
            if (allocation == null)
            {
                return false;
            }
            return true;
            
        }
        private  async Task<bool> CompareRequestedDays(CreateLeaveRequestCommand createLeaveRequestCommand , CancellationToken cancellationToken)
        {
            var UserId = _userService.UserId;
            var allocation = await _allocationRepository.GetUserAllocation(UserId, createLeaveRequestCommand.LeaveTypeId);
            int daysRequested = (int)(createLeaveRequestCommand.EndDate - createLeaveRequestCommand.StartDate).TotalDays;
            if (daysRequested > allocation?.NumberOfDays)
            {
                return false;
            }
            return true;
        }
    }
}

using AutoMapper;
using HR.LeaveManagement.Application.Contracts;
using HR.LeaveManagement.Application.Contracts.DaysCalculation;
using HR.LeaveManagement.Application.Contracts.Email;
using HR.LeaveManagement.Application.Contracts.Persistence;
using HR.LeaveManagement.Application.Exceptions;
using HR.LeaveManagement.Application.Models.Email;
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
        private readonly IEmailSender _emailSender;
        private readonly ILeaveAllocationRepository _leaveAllocationRepository;
        private readonly IMapper _mapper;
        private readonly ILeaveCalculator _leaveCalculator;

        public ChangeLeaveRequestApprovalCommandHandler(ILeaveRequestRepository requestRepository,
                                                IEmailSender emailSender,
                                                IMapper mapper,
                                                ILeaveAllocationRepository leaveAllocationRepository,
                                                ILeaveCalculator leaveCalculator)
        {
            _leaveCalculator = leaveCalculator;
            _leaveRequestRepository = requestRepository;
            this._emailSender = emailSender;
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
            leaveRequest.Approved = request.Approved;

            // Adjust the balance only when the approval state actually changes,
            // using the same working-day count and allocation year as the validator.
            if (request.Approved != wasApproved)
            {
                var allocation = await _leaveAllocationRepository.GetUserAllocationThisYear(
                    leaveRequest.RequestingEmployeeId, leaveRequest.LeaveTypeId, leaveRequest.StartDate.Year);
                if (allocation == null)
                {
                    throw new BadRequestException("The employee has no allocation for this leave type and year.");
                }

                if (request.Approved)
                {
                    var days = await _leaveCalculator.GetNetLeaveDaysAsync(leaveRequest.StartDate, leaveRequest.EndDate);
                    if (days > allocation.NumberOfDays)
                    {
                        throw new BadRequestException("The employee does not have enough days left for this request.");
                    }
                    allocation.NumberOfDays -= days;
                    leaveRequest.NumberOfDays = days;   // remembered, so undoing gives back exactly this
                }
                else
                {
                    // Un-approving: return what was taken (older requests didn't store it, so count again).
                    allocation.NumberOfDays += leaveRequest.NumberOfDays
                        ?? await _leaveCalculator.GetNetLeaveDaysAsync(leaveRequest.StartDate, leaveRequest.EndDate);
                    leaveRequest.NumberOfDays = null;
                }
                await _leaveAllocationRepository.UpdateAsync(allocation);
            }

            await _leaveRequestRepository.UpdateAsync(leaveRequest);
            try
            {
                var Email = new EmailMessage
                {
                    Body = $"Your leave Request Approval for {leaveRequest.StartDate:D} to {leaveRequest.EndDate:D} has been updated successfully",
                    Subject = "Leave Request Approval updated",
                    To = string.Empty //Get email from Employee record
                };
                await _emailSender.SendEmailAsync(Email);
            }
            catch (Exception ex)
            {
                // _appLogger.LogWarning(ex.Message);
            }
            return Unit.Value;
        }
    }
}

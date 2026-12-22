using AutoMapper;
using HR.LeaveManagement.Application.Contracts;
using HR.LeaveManagement.Application.Features.LeaveRequest.Shared;
using HR.LeaveManagement.Application.Contracts.Identity;
using HR.LeaveManagement.Application.Contracts.Logging;
using HR.LeaveManagement.Application.Contracts.Persistence;
using HR.LeaveManagement.Application.Exceptions;
using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HR.LeaveManagement.Application.Features.LeaveRequest.Commands.UpdateLeaveRequestCommand
{
    public class UpdateLeaveRequestCommandHandler : IRequestHandler<UpdateLeaveRequestCommand, Unit>
    {
        private readonly ILeaveRequestRepository _requestRepository;
        private readonly ILeaveTypeRepository _leaveTypeRepository;
        private readonly IMapper _mapper;
        private readonly ILeaveRequestNotifier _notifier;
        private readonly IUserService _userService;
        public UpdateLeaveRequestCommandHandler(ILeaveRequestRepository requestRepository,
                                                ILeaveTypeRepository leaveTypeRepository,
                                                IMapper mapper,
                                                ILeaveRequestNotifier notifier,
                                                IUserService userService)
        {
            _userService = userService;
            _requestRepository = requestRepository;
            this._leaveTypeRepository = leaveTypeRepository;
            this._mapper = mapper;
            _notifier = notifier;
        }
        public async Task<Unit> Handle(UpdateLeaveRequestCommand request, CancellationToken cancellationToken)
        {
            var leaveRequest = await _requestRepository.GetByIdAsync(request.Id);
            if (leaveRequest == null)
            {
                throw new NotFoundException(nameof(leaveRequest), request.Id);
            }
            if (!_userService.IsAdministrator && !leaveRequest.IsOwnedBy(_userService.UserId))
            {
                throw new ForbiddenException("You can only change your own leave requests.");
            }
            leaveRequest.ChangeDetails(request.StartDate, request.EndDate, request.LeaveTypeId, request.RequestComments);
            await _requestRepository.UpdateAsync(leaveRequest);
            await _notifier.NotifyEmployeeAsync(leaveRequest, "Leave Request updated",
                $"Your leave Request for {leaveRequest.StartDate:D} to {leaveRequest.EndDate:D} has been updated successfully");
            return Unit.Value;

        }
    }
}

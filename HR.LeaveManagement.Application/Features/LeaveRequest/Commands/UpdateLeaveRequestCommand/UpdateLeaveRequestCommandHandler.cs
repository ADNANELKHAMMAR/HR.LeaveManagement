using AutoMapper;
using HR.LeaveManagement.Application.Contracts;
using HR.LeaveManagement.Application.Contracts.Email;
using HR.LeaveManagement.Application.Contracts.Identity;
using HR.LeaveManagement.Application.Contracts.Logging;
using HR.LeaveManagement.Application.Contracts.Persistence;
using HR.LeaveManagement.Application.Exceptions;
using HR.LeaveManagement.Application.Models.Email;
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
        private readonly IEmailSender _emailSender;
        private readonly IUserService _userService;
        public UpdateLeaveRequestCommandHandler(ILeaveRequestRepository requestRepository,
                                                ILeaveTypeRepository leaveTypeRepository,
                                                IMapper mapper,
                                                IEmailSender emailSender,
                                                IUserService userService)
        {
            _userService = userService;
            _requestRepository = requestRepository;
            this._leaveTypeRepository = leaveTypeRepository;
            this._mapper = mapper;
            this._emailSender = emailSender;
        }
        public async Task<Unit> Handle(UpdateLeaveRequestCommand request, CancellationToken cancellationToken)
        {
            var leaveRequest = await _requestRepository.GetByIdAsync(request.Id);
            if (leaveRequest == null)
            {
                throw new NotFoundException(nameof(leaveRequest), request.Id);
            }
            if (!_userService.IsAdministrator && leaveRequest.RequestingEmployeeId != _userService.UserId)
            {
                throw new ForbiddenException("You can only change your own leave requests.");
            }
            // Approved or rejected requests have already been settled against the allocation:
            // changing their dates here would leave the balance wrong.
            if (leaveRequest.Cancelled || leaveRequest.Approved != null)
            {
                throw new BadRequestException("Only pending leave requests can be changed.");
            }
            _mapper.Map(request, leaveRequest);
            await _requestRepository.UpdateAsync(leaveRequest);
            //Send Mail
            try
            {
                var Email = new EmailMessage
                {
                    Body = $"Your leave Request for {request.StartDate} to {request.EndDate} has been updated successfully",
                    Subject = "Leave Request submitted",
                    To = string.Empty //Get email from Employee record
                };
                await _emailSender.SendEmailAsync(Email);
            }
            catch (Exception ex)
            {
                //_appLogger.LogWarning(ex.Message);
            }
            return Unit.Value;

        }
    }
}

using HR.LeaveManagement.Application.Contracts.Persistence;
using AutoMapper;
using FluentValidation;
using HR.LeaveManagement.Application.Contracts;
using HR.LeaveManagement.Application.Features.LeaveRequest.Shared;
using HR.LeaveManagement.Application.Contracts.Identity;
using HR.LeaveManagement.Application.Contracts.Logging;
using HR.LeaveManagement.Application.Exceptions;
using HR.LeaveManagement.Application.Features.LeaveRequest.Commands.UpdateLeaveRequestCommand;
using HR.LeaveManagement.Domain;
using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HR.LeaveManagement.Application.Features.LeaveRequest.Commands.CreateLeaveRequestCommand
{
    public class CreateLeaveRequestCommandHandler :
        IRequestHandler<CreateLeaveRequestCommand, int>
    {
        private readonly ILeaveRequestRepository _requestRepository;
        private readonly ILeaveTypeRepository _leaveTypeRepository;
        private readonly ILeaveAllocationRepository _allocationRepository;
        private readonly IMapper _mapper;
        private readonly ILeaveRequestNotifier _notifier;
        private readonly IAppLogger<CreateLeaveRequestCommandHandler> _appLogger;
        private readonly IUserService _userService;
        private readonly IUnitOfWork _unitOfWork;

        public CreateLeaveRequestCommandHandler(ILeaveRequestRepository requestRepository,
                                                ILeaveTypeRepository leaveTypeRepository,
                                                IMapper mapper,
                                                ILeaveRequestNotifier notifier,
                                                IAppLogger<CreateLeaveRequestCommandHandler> appLogger,
                                                IUserService userService,
                                                ILeaveAllocationRepository allocationRepository,
                                                IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
            _requestRepository = requestRepository;
            this._leaveTypeRepository = leaveTypeRepository;
            this._mapper = mapper;
            _notifier = notifier;
            this._appLogger = appLogger;
            _userService = userService;
            _allocationRepository = allocationRepository;
        }
        public async Task<int> Handle(CreateLeaveRequestCommand request, CancellationToken cancellationToken)
        {
            //var validator = new CreateLeaveRequestCommandValidator( _leaveTypeRepository);
            //var ValidationResult = await validator.ValidateAsync(request);
            //if (!ValidationResult.IsValid)
            //{
            //    throw new BadRequestException("Invalid Leave Request", ValidationResult);
            //}
            //Get requesting Employee id
            var employeId = _userService.UserId;
            //Check on employee allocation
            //var allocation = await _allocationRepository.GetUserAllocation(employeId, request.LeaveTypeId);
            //if(allocation == null)
            //{
            //    //ValidationResult.Errors.Add(new FluentValidation.Results.ValidationFailure(nameof(request.LeaveTypeId),
            //    //    "You don't have any allocations for this leave type."));
            //    throw new BadRequestException("You don't have any allocations for this leave type.");
            //}
            //int daysRequested = (int)(request.EndDate - request.StartDate).TotalDays;
            //if(daysRequested> allocation.NumberOfDays)
            //{
            //    //ValidationResult.Errors.Add(new FluentValidation.Results.ValidationFailure(nameof(request.LeaveTypeId),
            //    //    "You don't have enaugh days for this request."));
            //    throw new BadRequestException("You don't have enaugh days for this request.");
            //}
            //create leave Request
            var leaveRequest = _mapper.Map<Domain.LeaveRequest>(request);
            try
            {
                leaveRequest.RequestingEmployeeId = employeId;
                leaveRequest.DateRequested = DateTime.Now;
                await _requestRepository.CreateAsync(leaveRequest);
                // Save now so the database assigns the new Id (the transaction behavior saves after the handler returns).
                await _unitOfWork.SaveChangesAsync(cancellationToken);
            }
            catch (Exception e)
            {

                throw new BadRequestException(e.Message);
            }
            
            
            await _notifier.NotifyEmployeeAsync(leaveRequest, "Leave Request created",
                $"Your leave Request for {leaveRequest.StartDate:D} to {leaveRequest.EndDate:D} has been created successfully");
            return leaveRequest.Id;
        }
    }
}

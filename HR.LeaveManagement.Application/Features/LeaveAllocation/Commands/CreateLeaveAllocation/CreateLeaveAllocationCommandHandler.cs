using AutoMapper;
using HR.LeaveManagement.Application.Contracts;
using HR.LeaveManagement.Application.Contracts.Identity;
using HR.LeaveManagement.Application.Contracts.Logging;
using HR.LeaveManagement.Application.Contracts.Persistence;
using HR.LeaveManagement.Application.Exceptions;
using HR.LeaveManagement.Domain;
using MediatR;
using System;
using System.Collections.Generic;
using System.Diagnostics.SymbolStore;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Input;

namespace HR.LeaveManagement.Application.Features.LeaveAllocation.Commands.CreateLeaveAllocation
{
    public class CreateLeaveAllocationCommandHandler : IRequestHandler<CreateLeaveAllocationCommand, Unit>
    {
        private readonly ILeaveAllocationRepository _leaveAllocation;
        private readonly IMapper _mapper;
        private readonly ILeaveTypeRepository _leaveType;
        //private readonly IAppLogger<CreateLeaveAllocationCommandHandler> _appLogger;
        private readonly IUserService _userService;

        public CreateLeaveAllocationCommandHandler(ILeaveAllocationRepository leaveAllocation,
                                                   IMapper mapper, ILeaveTypeRepository leaveType
                                                   , IUserService userService)
        {
            this._leaveAllocation = leaveAllocation;
            _mapper = mapper;
            this._leaveType = leaveType;
          //  this._appLogger = appLogger;
            _userService = userService;
        }
        public async Task<Unit> Handle(CreateLeaveAllocationCommand request, CancellationToken cancellationToken)
        {
            //var validator = new CreateLeaveAllocationCommandValidator(_leaveType);
            //var validationResult = await validator.ValidateAsync(request);
            //if (!validationResult.IsValid)
            //{
            //    _appLogger.LogWarning(validationResult.Errors.First().ErrorMessage);
            //    throw new BadRequestException("Invalid leave allocation Request", validationResult);
            //}
            var leaveType = await _leaveType.GetByIdAsync(request.leaveTypeId)
                ?? throw new NotFoundException(nameof(Domain.LeaveType), request.leaveTypeId);
            //Get Employyes
            var employees = await _userService.GetEmployees();
            //Get Period
            var period = DateTime.Now.Year;
            var allocations = new List<Domain.LeaveAllocation>();
            //Assign Allocations if an allocation doesn't already exist for period and leave type
            foreach (var emp in employees)
            {
                var allocationExist = await _leaveAllocation.AllocationExists(emp.Id, leaveType.Id, period);
                if (!allocationExist)
                {
                    allocations.Add(new Domain.LeaveAllocation
                    {
                        EmployeeId = emp.Id,
                        LeaveTypeId = leaveType.Id,
                        Period = period,
                        NumberOfDays = leaveType.DefaultDays
                    });
                }
            }
            if (allocations.Any())
                await _leaveAllocation.AddAllocations(allocations);

            return Unit.Value;
        }
    }
}

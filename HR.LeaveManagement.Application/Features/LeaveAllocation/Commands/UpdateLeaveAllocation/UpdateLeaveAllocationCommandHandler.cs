using AutoMapper;
using HR.LeaveManagement.Application.Contracts;
using HR.LeaveManagement.Application.Contracts.Logging;
using HR.LeaveManagement.Application.Contracts.Persistence;
using HR.LeaveManagement.Application.Exceptions;
using HR.LeaveManagement.Application.Features.LeaveAllocation.Commands.CreateLeaveAllocation;
using MediatR;
using Microsoft.VisualBasic;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HR.LeaveManagement.Application.Features.LeaveAllocation.Commands.UpdateLeaveAllocation
{
    public class UpdateLeaveAllocationCommandHandler : IRequestHandler<UpdateLeaveAllocationCommand, Unit>, ICommande
    {
        private readonly ILeaveAllocationRepository _leaveAllocation;
        private readonly IMapper _mapper;
        private readonly ILeaveTypeRepository _leaveType;

        public UpdateLeaveAllocationCommandHandler(ILeaveAllocationRepository leaveAllocation,
                                                   IMapper mapper, ILeaveTypeRepository leaveType)
        {
            this._leaveAllocation = leaveAllocation;
            _mapper = mapper;
            this._leaveType = leaveType;
        }
        public async Task<Unit> Handle(UpdateLeaveAllocationCommand request, CancellationToken cancellationToken)
        {
            var leaveAllocation = await _leaveAllocation.GetByIdAsync(request.Id);
            _mapper.Map(request, leaveAllocation);
            await _leaveAllocation.UpdateAsync(leaveAllocation);
            return Unit.Value;
        }
    }
}

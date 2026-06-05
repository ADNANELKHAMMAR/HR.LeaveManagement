using HR.LeaveManagement.Application.Contracts;
using HR.LeaveManagement.Application.Contracts.Logging;
using HR.LeaveManagement.Application.Contracts.Persistence;
using HR.LeaveManagement.Application.Exceptions;
using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HR.LeaveManagement.Application.Features.LeaveAllocation.Commands.DeleteLeaveAllocation
{
    public class DeleteLeaveAllocationCommandHandler :
        IRequestHandler<DeleteLeaveAllocationCommand, Unit>, ICommande
    {
        private readonly ILeaveAllocationRepository _leaveAllocation;

        public DeleteLeaveAllocationCommandHandler
            (ILeaveAllocationRepository leaveAllocation)
        {
            this._leaveAllocation = leaveAllocation;
        }
        public async Task<Unit> Handle(DeleteLeaveAllocationCommand request, CancellationToken cancellationToken)
        {
            var leaveAllocation = await _leaveAllocation.GetByIdAsync(request.Id);
            await _leaveAllocation.DeleteAsync(leaveAllocation);
            return Unit.Value;
        }
    }
}

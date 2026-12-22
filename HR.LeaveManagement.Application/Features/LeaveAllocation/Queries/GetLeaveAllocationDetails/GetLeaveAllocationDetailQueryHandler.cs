using AutoMapper;
using HR.LeaveManagement.Application.Contracts.Identity;
using HR.LeaveManagement.Application.Contracts.Persistence;
using HR.LeaveManagement.Application.Exceptions;
using HR.LeaveManagement.Application.Features.LeaveAllocation.Queries.GetAllLeaveAllocations;
using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HR.LeaveManagement.Application.Features.LeaveAllocation.Queries.GetLeaveAllocationDetails
{
    public class GetLeaveAllocationDetailQueryHandler : IRequestHandler<GetLeaveAllocationDetailQuery, LeaveAllocationDetailDto>
    {
        private readonly ILeaveAllocationRepository _leaveAllocation;
        private readonly IMapper _mapper;
        private readonly IUserService _userService;

        public GetLeaveAllocationDetailQueryHandler(ILeaveAllocationRepository leaveAllocation, IMapper mapper, IUserService userService)
        {
            _userService = userService;
            this._leaveAllocation = leaveAllocation;
            _mapper = mapper;
        }
        public async Task<LeaveAllocationDetailDto> Handle(GetLeaveAllocationDetailQuery request, CancellationToken cancellationToken)
        {
            var leaveAllocation = await _leaveAllocation.GetLeaveAllocationWithDetails(request.id);
            if (leaveAllocation == null)
            {
                throw new NotFoundException(nameof(leaveAllocation), request.id);
            }
            if (!_userService.IsAdministrator && leaveAllocation.EmployeeId != _userService.UserId)
            {
                throw new ForbiddenException("You can only view your own leave allocations.");
            }
            return _mapper.Map<LeaveAllocationDetailDto>(leaveAllocation);
        }
    }
}

using AutoMapper;
using HR.LeaveManagement.Application.Contracts.Identity;
using HR.LeaveManagement.Application.Contracts.Logging;
using HR.LeaveManagement.Application.Contracts.Persistence;
using HR.LeaveManagement.Domain;
using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HR.LeaveManagement.Application.Features.LeaveAllocation.Queries.GetAllLeaveAllocations
{
    public class GetLeaveAllocationsQueryHandler
        : IRequestHandler<GetLeaveAllocationsQuery, List<LeaveAllocationDto>>
    {
        private readonly ILeaveAllocationRepository _leaveAllocation;
        private readonly IMapper _mapper;
        private readonly IUserService _userService;

        public GetLeaveAllocationsQueryHandler(ILeaveAllocationRepository leaveAllocation, IMapper mapper, IUserService userService)
        {
            this._leaveAllocation = leaveAllocation;
            _mapper = mapper;
            _userService = userService;
        }

        public async Task<List<LeaveAllocationDto>> Handle(GetLeaveAllocationsQuery request, CancellationToken cancellationToken)
        {
            var LeaveAllocations = new List<Domain.LeaveAllocation>();
            if (request.IsloggedIn)
            {
                var userId = _userService.UserId;
                LeaveAllocations =await _leaveAllocation.GetLeaveAllocationsWithDetails(userId);

            }
            else
                LeaveAllocations = await _leaveAllocation.GetLeaveAllocationsWithDetails();
            return _mapper.Map<List<LeaveAllocationDto>>(LeaveAllocations);
        }
    }
}

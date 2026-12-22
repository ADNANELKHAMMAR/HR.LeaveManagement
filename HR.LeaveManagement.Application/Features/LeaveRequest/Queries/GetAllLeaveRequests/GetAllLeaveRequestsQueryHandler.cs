using AutoMapper;
using HR.LeaveManagement.Application.Contracts.Identity;
using HR.LeaveManagement.Application.Contracts.Persistence;
using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HR.LeaveManagement.Application.Features.LeaveRequest.Queries.GetAllLeaveRequests
{
    public class GetAllLeaveRequestsQueryHandler :
        IRequestHandler<GetAllLeaveRequestsQuery, List<LeaveRequestListDto>>
    {
        private readonly ILeaveRequestRepository _requestRepository;
        private readonly IMapper _mapper;
        private readonly IUserService _userService;

        public GetAllLeaveRequestsQueryHandler(ILeaveRequestRepository requestRepository, IMapper mapper, IUserService userService)
        {
            this._requestRepository = requestRepository;
            this._mapper = mapper;
            _userService = userService;
        }
        public async Task<List<LeaveRequestListDto>> Handle(GetAllLeaveRequestsQuery request, CancellationToken cancellationToken)
        {
            var leaveRequests = new List<Domain.LeaveRequest>();
            var Requests = new List<LeaveRequestListDto>();
            if(request.isLoggedUser)
            {
                var userId = _userService.UserId;
                leaveRequests =await  _requestRepository.GetLeaveRequestsWithDetails(userId);
                var employee =await _userService.GetEmployee(userId);
                Requests = _mapper.Map<List<LeaveRequestListDto>>(leaveRequests);
                foreach (var req in Requests)
                {
                    req.employee = employee;
                }
            }
            else
            {
                leaveRequests =await _requestRepository.GetLeaveRequestsWithDetails();
                Requests = _mapper.Map<List<LeaveRequestListDto>>(leaveRequests);
                // One lookup for all employees instead of one per request.
                var employees = await _userService.GetEmployeesByIds(Requests.Select(r => r.RequestingEmployeeId));
                foreach (var req in Requests)
                {
                    req.employee = employees.GetValueOrDefault(req.RequestingEmployeeId);
                }
            }
            return Requests;
        }
    }
}

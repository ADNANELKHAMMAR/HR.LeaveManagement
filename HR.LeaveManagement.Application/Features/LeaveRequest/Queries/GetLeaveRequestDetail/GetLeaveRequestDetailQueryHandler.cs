using AutoMapper;
using HR.LeaveManagement.Application.Contracts.Identity;
using HR.LeaveManagement.Application.Contracts.Persistence;
using HR.LeaveManagement.Application.Exceptions;
using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HR.LeaveManagement.Application.Features.LeaveRequest.Queries.GetLeaveRequestDetail
{
    public class GetLeaveRequestDetailQueryHandler : IRequestHandler<GetLeaveRequestDetailQuery, LeaveRequestDetailDto>
    {
        private readonly ILeaveRequestRepository _requestRepository;
        private readonly IMapper _mapper;
        private readonly IUserService _userService;

        public GetLeaveRequestDetailQueryHandler(ILeaveRequestRepository requestRepository, IMapper mapper, IUserService userService)
        {
            this._requestRepository = requestRepository;
            this._mapper = mapper;
            _userService = userService;
        }
        public async Task<LeaveRequestDetailDto> Handle(GetLeaveRequestDetailQuery request, CancellationToken cancellationToken)
        {
            var LeaveRequest = await _requestRepository.GetLeaveRequestWithDetails(request.id);
            if (LeaveRequest == null)
            {
                throw new NotFoundException(nameof(LeaveRequest),request.id);
            }
            if (!_userService.IsAdministrator && LeaveRequest.RequestingEmployeeId != _userService.UserId)
            {
                throw new ForbiddenException("You can only view your own leave requests.");
            }
            var LeaveRequestDto = _mapper.Map<LeaveRequestDetailDto>(LeaveRequest);
            LeaveRequestDto.employee = await _userService.GetEmployee(LeaveRequest.RequestingEmployeeId);
            return LeaveRequestDto;
        }
    }
}

using AutoMapper;
using Blazored.LocalStorage;
using HR.LeaveManagement.BlazorUI.Contracts;
using HR.LeaveManagement.BlazorUI.Models.LeaveAllocations;
using HR.LeaveManagement.BlazorUI.Models.LeaveRequests;
using HR.LeaveManagement.BlazorUI.Services.Base;

namespace HR.LeaveManagement.BlazorUI.Services
{
    public class LeaveRequestService : BaseHttpService, ILeaveRequestService
    {
        private readonly ILocalStorageService _localStorage;
        private readonly IMapper _mapper;
        public LeaveRequestService(IClient client, ILocalStorageService localStorage,IMapper mapper) : base(client, localStorage)
        {
            _localStorage = localStorage;
            _mapper = mapper;
        }

        public async Task ApproveLeaveRequest(int id, bool approvalStatus)
        {
            var request = new ChangeLeaveRequestApprovalCommand() { Approved = approvalStatus ,Id =id};
            await _client.UpdateApprovalAsync(request);
        }

        public async Task<Response<Guid>> CreateLeaveRequest(LeaveRequestVM leaveRequest)
        {
            try
            {
                
                CreateLeaveRequestCommand createLeaveRequestCmd = new CreateLeaveRequestCommand()
                {
                    StartDate = leaveRequest.StartDate,
                    EndDate = leaveRequest.EndDate,
                    LeaveTypeId = leaveRequest.LeaveTypeId,
                    RequestComments = leaveRequest.RequestComments
                };
                await _client.LeaveRequestPOSTAsync(createLeaveRequestCmd);
                return new Response<Guid>()
                {
                    Message = "successfully created",
                    Success = true
                };
            }
            catch (ApiException ex)
            {
                return ConvertApiException<Guid>(ex);
            }
        }


        public Task DeleteLeaveRequest(int id)
        {
            throw new NotImplementedException();
        }

        public async Task<AdminLeaveRequestViewVM> GetAdminLeaveRequestList()
        {
            var leaveRequests = await _client.LeaveRequestAllAsync(isLoggedInUser: false);
            var leaverequestVms = _mapper.Map<List<LeaveRequestVM>>(leaveRequests);
            var model = new AdminLeaveRequestViewVM()
            {
                TotalRequests = leaveRequests.Count,
                ApprovedRequests = leaveRequests.Count(r => r.Approved == true && !r.Cancelled),
                rejectedRequests = leaveRequests.Count(r => r.Approved == false && !r.Cancelled),
                PendingRequests = leaveRequests.Count(r => r.Approved == null && !r.Cancelled),
                LeaveRequests = leaverequestVms//_mapper.Map<List<LeaveRequestVM>>(leaveRequests)
            };
            return model;
        }

        public async Task<LeaveRequestVM> GetLeaveRequest(int id)
        {
           var leaveRequest  = await _client.LeaveRequestGETAsync(id);
            
               var LRequestVM =  _mapper.Map<LeaveRequestVM>(leaveRequest);
            return LRequestVM;
        }

        public async Task<EmployeeLeaveRequestViewVM> GetUserLeaveRequestList()
        {
            var leaveRequests = await _client.LeaveRequestAllAsync(true);
            var leaveAllocations = await _client.LeaveAllocationsAllAsync(true);
            var model = new EmployeeLeaveRequestViewVM()
            {
                leaveAllocations = _mapper.Map<List<leaveAllocationVM>>(leaveAllocations),
                LeaveRequests = _mapper.Map<List<LeaveRequestVM>>(leaveRequests)
            };
            return model;
        }
        public async Task<Response<Guid>> CancelLeaveRequest(int id)
        {
            try
            {
                var response = new Response<Guid>();
                var request = new CancelLeaveRequestCommand { Id = id };
                await _client.CancelRequestAsync(request);
                return response;
            }
            catch (ApiException ex)
            {
                return ConvertApiException<Guid>(ex);
            }
        }
    }
}

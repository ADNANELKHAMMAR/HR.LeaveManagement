using Blazored.LocalStorage;
using HR.LeaveManagement.BlazorUI.Contracts;
using HR.LeaveManagement.BlazorUI.Services.Base;

namespace HR.LeaveManagement.BlazorUI.Services
{
    public class LeaveAllocationService : BaseHttpService, ILeaveAllocationService
    {
        protected readonly ILocalStorageService _localStorage;
        public LeaveAllocationService(IClient client, ILocalStorageService localStorage) : base(client,localStorage)
        {
        }

        public async Task<Response<Guid>> CreateLeaveAllocations(int leaveTypeId)
        {
            try
            {
                
                CreateLeaveAllocationCommand CreateAllocationCmd = new() { LeaveTypeId = leaveTypeId };
                await _client.LeaveAllocationsPOSTAsync(CreateAllocationCmd);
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
    }
}

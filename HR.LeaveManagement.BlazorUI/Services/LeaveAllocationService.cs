using AutoMapper;
using Blazored.LocalStorage;
using HR.LeaveManagement.BlazorUI.Contracts;
using HR.LeaveManagement.BlazorUI.Models.LeaveAllocations;
using HR.LeaveManagement.BlazorUI.Services.Base;

namespace HR.LeaveManagement.BlazorUI.Services
{
    public class LeaveAllocationService : BaseHttpService, ILeaveAllocationService
    {
        private readonly IMapper _mapper;

        public LeaveAllocationService(IClient client, ILocalStorageService localStorage, IMapper mapper) : base(client, localStorage)
        {
            _mapper = mapper;
        }

        public async Task<Response<Guid>> CreateLeaveAllocations(int leaveTypeId)
        {
            try
            {
                var response = new Response<Guid>();
                CreateLeaveAllocationCommand createLeaveAllocation = new() { LeaveTypeId = leaveTypeId };
                await _client.LeaveAllocationsPOSTAsync(createLeaveAllocation);
                return response;
            }
            catch (ApiException ex)
            {
                return ConvertApiException<Guid>(ex);
            }
        }

        public async Task<Response<int>> CreateLeaveAllocation(IndividualAllocationDto allocation)
        {
            try
            {
                var command = _mapper.Map<CreateIndividualLeaveAllocationRequest>(allocation);
                var allocationId = await _client.LeaveAllocationsIndividualPOSTAsync(command);
                return new Response<int>
                {
                    Message = "Leave allocation created.",
                    Success = true,
                    Data = allocationId
                };
            }
            catch (ApiException ex)
            {
                return ConvertApiException<int>(ex);
            }
        }

        public async Task<Response<int>> CreateBulkLeaveAllocations(List<IndividualAllocationDto> allocations)
        {
            try
            {
                var bulkCommand = new CreateBulkLeaveAllocationRequest
                {
                    Allocations = _mapper.Map<List<CreateIndividualLeaveAllocationRequest>>(allocations)
                };

                var result = await _client.LeaveAllocationsBulkPOSTAsync(bulkCommand);
                var skipped = allocations.Count - result.CreatedCount;
                return new Response<int>
                {
                    Message = skipped > 0
                        ? $"Created {result.CreatedCount} allocation(s). {skipped} already existed and were skipped."
                        : $"Created {result.CreatedCount} allocation(s).",
                    Success = true,
                    Data = result.CreatedCount
                };
            }
            catch (ApiException ex)
            {
                return ConvertApiException<int>(ex);
            }
        }

        public async Task<Response<Guid>> DeleteLeaveAllocation(int id)
        {
            try
            {
                await _client.LeaveAllocationsDELETEAsync(id);
                return new Response<Guid>
                {
                    Message = "Leave allocation deleted.",
                    Success = true
                };
            }
            catch (ApiException ex)
            {
                return ConvertApiException<Guid>(ex);
            }
        }

        public async Task<List<Models.LeaveAllocations.LeaveAllocationDto>> GetLeaveAllocations()
        {
            var allocations = await _client.LeaveAllocationsAllAsync(false);
            return _mapper.Map<List<Models.LeaveAllocations.LeaveAllocationDto>>(allocations);
        }
    }
}

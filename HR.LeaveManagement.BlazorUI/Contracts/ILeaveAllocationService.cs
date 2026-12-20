using HR.LeaveManagement.BlazorUI.Models.LeaveAllocations;
using HR.LeaveManagement.BlazorUI.Services.Base;

namespace HR.LeaveManagement.BlazorUI.Contracts
{
    public interface ILeaveAllocationService
    {
        Task<Response<Guid>> CreateLeaveAllocations(int leaveTypeId);
        Task<Response<int>> CreateLeaveAllocation(IndividualAllocationDto allocation);
        Task<Response<int>> CreateBulkLeaveAllocations(List<IndividualAllocationDto> allocations);
        Task<Response<Guid>> DeleteLeaveAllocation(int id);
        Task<List<Models.LeaveAllocations.LeaveAllocationDto>> GetLeaveAllocations();
    }
}

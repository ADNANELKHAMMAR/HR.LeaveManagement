using AutoMapper;
using HR.LeaveManagement.Application.Features.LeaveAllocation.Commands.CreateBulkLeaveAllocation;
using HR.LeaveManagement.Application.Features.LeaveAllocation.Commands.CreateIndividualLeaveAllocation;
using HR.LeaveManagement.Application.Features.LeaveAllocation.Commands.CreateLeaveAllocation;
using HR.LeaveManagement.Application.Features.LeaveAllocation.Commands.DeleteLeaveAllocation;
using HR.LeaveManagement.Application.Features.LeaveAllocation.Commands.UpdateLeaveAllocation;
using HR.LeaveManagement.Application.Features.LeaveAllocation.Queries.GetAllLeaveAllocations;
using HR.LeaveManagement.Application.Features.LeaveAllocation.Queries.GetLeaveAllocationDetails;
using HR.LeaveManagement.Domain;

namespace HR.LeaveManagement.Application.MappingProfiles
{
    public class LeaveAllocationProfile : Profile
    {
        public LeaveAllocationProfile()
        {
            CreateMap<LeaveAllocation,LeaveAllocationDetailDto>();
            CreateMap<LeaveAllocation,LeaveAllocationDto>();
            CreateMap<LeaveAllocation, CreateLeaveAllocationCommand>();
            CreateMap<LeaveAllocation, UpdateLeaveAllocationCommand>();
            CreateMap<LeaveAllocation, DeleteLeaveAllocationCommand>();
        }
    }
}

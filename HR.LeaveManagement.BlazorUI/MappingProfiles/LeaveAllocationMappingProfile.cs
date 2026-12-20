using AutoMapper;
using HR.LeaveManagement.BlazorUI.Models;
using HR.LeaveManagement.BlazorUI.Models.LeaveAllocations;
using HR.LeaveManagement.BlazorUI.Services.Base;

namespace HR.LeaveManagement.BlazorUI.MappingProfiles
{
    public class LeaveAllocationMappingProfile : Profile
    {
        public LeaveAllocationMappingProfile()
        {
            // Page model -> API request
            CreateMap<IndividualAllocationDto, CreateIndividualLeaveAllocationRequest>();

            // API response -> page models (LeaveTypeName is flattened from LeaveType.Name)
            CreateMap<Services.Base.LeaveAllocationDto, Models.LeaveAllocations.LeaveAllocationDto>();
            CreateMap<EmployeeWithRoleDto, EmployeeVM>();
        }
    }
}

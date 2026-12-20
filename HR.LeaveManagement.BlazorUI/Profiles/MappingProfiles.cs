using AutoMapper;
using HR.LeaveManagement.BlazorUI.Models;
using HR.LeaveManagement.BlazorUI.Models.LeaveAllocations;
using HR.LeaveManagement.BlazorUI.Models.LeaveRequests;
using HR.LeaveManagement.BlazorUI.Models.LeaveTypes;
using HR.LeaveManagement.BlazorUI.Services.Base;

namespace HR.LeaveManagement.BlazorUI.Profiles
{
    public class MappingProfiles : Profile
    {
        public MappingProfiles()
        {
            CreateMap<LeaveTypeDto, LeaveTypeVM>().ReverseMap();
            CreateMap<UpdateLeaveTypeCommand, LeaveTypeVM>().ReverseMap();
            CreateMap<CreateLeaveTypeCommand, LeaveTypeVM>().ReverseMap();
            CreateMap<LeaveTypeDetailsDto, LeaveTypeVM>().ReverseMap();
            ////////////////////////////////////////////////////////////
            CreateMap<LeaveRequestListDto, LeaveRequestVM>()
                .ForMember(q=>q.DateRequested ,opt=>opt.MapFrom(x=>x.DateRequested))
                .ForMember(q=>q.StartDate ,opt=>opt.MapFrom(x=>x.StartDate))
                .ForMember(q=>q.EndDate ,opt=>opt.MapFrom(x=>x.EndDate))
                .ReverseMap();
            CreateMap<LeaveRequestDetailDto, LeaveRequestVM>()
                .ForMember(q => q.DateRequested, opt => opt.MapFrom(x => x.DateRequested))
                .ForMember(q => q.StartDate, opt => opt.MapFrom(x => x.StartDate))
                .ForMember(q => q.EndDate, opt => opt.MapFrom(x => x.EndDate))
                .ReverseMap();
            CreateMap<CreateLeaveRequestCommand, LeaveRequestVM>().ReverseMap();
            CreateMap<UpdateLeaveRequestCommand, LeaveRequestVM>().ReverseMap();
            CreateMap<CancelLeaveRequestCommand, LeaveRequestVM>().ReverseMap();
            /////////////////////
            CreateMap<Services.Base.LeaveAllocationDto, leaveAllocationVM>().ReverseMap();
            /////////////////////
            CreateMap<Employee, EmployeeVM>().ReverseMap();
        }

    }
}

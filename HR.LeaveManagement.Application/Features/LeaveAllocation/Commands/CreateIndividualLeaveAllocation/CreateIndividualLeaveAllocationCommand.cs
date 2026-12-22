using HR.LeaveManagement.Application.Contracts;
using MediatR;

namespace HR.LeaveManagement.Application.Features.LeaveAllocation.Commands.CreateIndividualLeaveAllocation
{
    public class CreateIndividualLeaveAllocationCommand : IRequest<int>, ICommand
    {
        public string EmployeeId { get; set; }
        public int LeaveTypeId { get; set; }
        public int NumberOfDays { get; set; }
        public int Period { get; set; }
    }
}
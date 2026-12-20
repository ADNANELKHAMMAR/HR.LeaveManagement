using HR.LeaveManagement.Application.Contracts;
using MediatR;
using System.Collections.Generic;

namespace HR.LeaveManagement.Application.Features.LeaveAllocation.Commands.CreateBulkLeaveAllocation
{
    public class CreateBulkLeaveAllocationCommand : IRequest<int>, ICommande
    {
        public List<IndividualAllocationDto> Allocations { get; set; } = new List<IndividualAllocationDto>();
    }
    
    public class IndividualAllocationDto
    {
        public string EmployeeId { get; set; }
        public int LeaveTypeId { get; set; }
        public int NumberOfDays { get; set; }
        public int Period { get; set; }
    }
}
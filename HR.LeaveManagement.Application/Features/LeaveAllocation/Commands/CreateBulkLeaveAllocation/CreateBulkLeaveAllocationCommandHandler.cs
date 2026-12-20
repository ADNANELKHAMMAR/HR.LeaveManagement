using HR.LeaveManagement.Application.Contracts.Persistence;
using HR.LeaveManagement.Application.Exceptions;
using HR.LeaveManagement.Domain;
using MediatR;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;

namespace HR.LeaveManagement.Application.Features.LeaveAllocation.Commands.CreateBulkLeaveAllocation
{
    public class CreateBulkLeaveAllocationCommandHandler : IRequestHandler<CreateBulkLeaveAllocationCommand, int>
    {
        private readonly ILeaveAllocationRepository _leaveAllocationRepository;
        private readonly ILeaveTypeRepository _leaveTypeRepository;

        public CreateBulkLeaveAllocationCommandHandler(
            ILeaveAllocationRepository leaveAllocationRepository,
            ILeaveTypeRepository leaveTypeRepository)
        {
            _leaveAllocationRepository = leaveAllocationRepository;
            _leaveTypeRepository = leaveTypeRepository;
        }

        public async Task<int> Handle(CreateBulkLeaveAllocationCommand request, CancellationToken cancellationToken)
        {
            if (request.Allocations == null || !request.Allocations.Any())
            {
                throw new BadRequestException("No allocations provided for bulk creation.");
            }

            var createdCount = 0;
            var leaveTypeIds = request.Allocations.Select(a => a.LeaveTypeId).Distinct();
            
            // Validate all leave types exist
            foreach (var leaveTypeId in leaveTypeIds)
            {
                var leaveType = await _leaveTypeRepository.GetByIdAsync(leaveTypeId);
                if (leaveType == null)
                {
                    throw new NotFoundException(nameof(LeaveType), leaveTypeId);
                }
            }

            // Process each allocation
            foreach (var allocationDto in request.Allocations)
            {
                // Check if allocation already exists
                var allocationExists = await _leaveAllocationRepository.AllocationExists(
                    allocationDto.EmployeeId, allocationDto.LeaveTypeId, allocationDto.Period);

                if (allocationExists)
                {
                    continue; // Skip existing allocations
                }

                // Create the allocation
                var allocation = new Domain.LeaveAllocation
                {
                    EmployeeId = allocationDto.EmployeeId,
                    LeaveTypeId = allocationDto.LeaveTypeId,
                    NumberOfDays = allocationDto.NumberOfDays,
                    Period = allocationDto.Period
                };

                await _leaveAllocationRepository.CreateAsync(allocation);
                createdCount++;
            }

            return createdCount;
        }
    }
}
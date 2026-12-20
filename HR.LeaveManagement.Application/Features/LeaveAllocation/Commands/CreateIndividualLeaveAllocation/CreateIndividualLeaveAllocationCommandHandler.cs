using HR.LeaveManagement.Persistence.UnitOfWork;
using AutoMapper;
using HR.LeaveManagement.Application.Contracts.Persistence;
using HR.LeaveManagement.Application.Exceptions;
using HR.LeaveManagement.Domain;
using MediatR;
using System.Threading;
using System.Threading.Tasks;

namespace HR.LeaveManagement.Application.Features.LeaveAllocation.Commands.CreateIndividualLeaveAllocation
{
    public class CreateIndividualLeaveAllocationCommandHandler : IRequestHandler<CreateIndividualLeaveAllocationCommand, int>
    {
        private readonly ILeaveAllocationRepository _leaveAllocationRepository;
        private readonly ILeaveTypeRepository _leaveTypeRepository;
        private readonly IMapper _mapper;
        private readonly IUnitOfWork _unitOfWork;

        public CreateIndividualLeaveAllocationCommandHandler(
            ILeaveAllocationRepository leaveAllocationRepository,
            ILeaveTypeRepository leaveTypeRepository,
            IMapper mapper,
            IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
            _leaveAllocationRepository = leaveAllocationRepository;
            _leaveTypeRepository = leaveTypeRepository;
            _mapper = mapper;
        }

        public async Task<int> Handle(CreateIndividualLeaveAllocationCommand request, CancellationToken cancellationToken)
        {
            // Validate leave type exists
            var leaveType = await _leaveTypeRepository.GetByIdAsync(request.LeaveTypeId);
            if (leaveType == null)
            {
                throw new NotFoundException(nameof(LeaveType), request.LeaveTypeId);
            }

            // Check if allocation already exists for this employee, leave type, and period
            var allocationExists = await _leaveAllocationRepository.AllocationExists(
                request.EmployeeId, request.LeaveTypeId, request.Period);

            if (allocationExists)
            {
                throw new BadRequestException("An allocation already exists for this employee, leave type, and period.");
            }

            // Create the allocation
            var allocation = new Domain.LeaveAllocation
            {
                EmployeeId = request.EmployeeId,
                LeaveTypeId = request.LeaveTypeId,
                NumberOfDays = request.NumberOfDays,
                Period = request.Period
            };

            await _leaveAllocationRepository.CreateAsync(allocation);
            // Save now so the database assigns the new Id (the transaction behavior saves after the handler returns).
            await _unitOfWork.SaveChangesAsync(cancellationToken);

            return allocation.Id;
        }
    }
}
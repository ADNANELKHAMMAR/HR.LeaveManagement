using AutoMapper;
using HR.LeaveManagement.Application.Contracts.DaysCalculation;
using HR.LeaveManagement.Application.Contracts.Identity;
using HR.LeaveManagement.Application.Contracts.Persistence;
using HR.LeaveManagement.Application.Exceptions;
using HR.LeaveManagement.Application.Features.LeaveRequest.Commands.CancelLeaveRequestCommand;
using HR.LeaveManagement.Application.Features.LeaveRequest.Commands.ChangeLeaveRequestApprovalCommand;
using HR.LeaveManagement.Application.Features.LeaveRequest.Commands.UpdateLeaveRequestCommand;
using HR.LeaveManagement.Application.Features.LeaveRequest.Shared;
using HR.LeaveManagement.Domain;
using HR.LeaveManagement.Domain.Exceptions;
using Moq;
using Shouldly;

namespace HR.LeaveManagement.Application.UnitTests.Features.LeaveRequests
{
    public class LeaveRequestHandlerTests
    {
        private const string Owner = "emp-1";
        private const string OtherEmployee = "emp-2";

        private readonly Mock<ILeaveRequestRepository> _requests = new();
        private readonly Mock<ILeaveAllocationRepository> _allocations = new();
        private readonly Mock<ILeaveCalculator> _calculator = new();
        private readonly Mock<ILeaveRequestNotifier> _notifier = new();
        private readonly Mock<IUserService> _user = new();

        private readonly LeaveRequest _request;
        private readonly LeaveAllocation _allocation;

        public LeaveRequestHandlerTests()
        {
            _request = new LeaveRequest
            {
                Id = 1,
                StartDate = new DateTime(2026, 3, 2),
                EndDate = new DateTime(2026, 3, 6),
                LeaveTypeId = 1,
                RequestingEmployeeId = Owner
            };
            _allocation = new LeaveAllocation { Id = 7, EmployeeId = Owner, LeaveTypeId = 1, Period = 2026, NumberOfDays = 10 };

            _requests.Setup(r => r.GetByIdAsync(1)).ReturnsAsync(_request);
            _allocations.Setup(a => a.GetUserAllocationThisYear(Owner, 1, 2026)).ReturnsAsync(_allocation);
            _calculator.Setup(c => c.GetNetLeaveDaysAsync(It.IsAny<DateTime>(), It.IsAny<DateTime>())).ReturnsAsync(5);
        }

        private void SignedInAs(string userId, bool admin = false)
        {
            _user.Setup(u => u.UserId).Returns(userId);
            _user.Setup(u => u.IsAdministrator).Returns(admin);
        }

        private ChangeLeaveRequestApprovalCommandHandler ApprovalHandler() =>
            new(_requests.Object, _notifier.Object, Mock.Of<IMapper>(), _allocations.Object, _calculator.Object);

        private CancelLeaveRequestCommandHandler CancelHandler() =>
            new(_requests.Object, _notifier.Object, _allocations.Object, _calculator.Object, _user.Object);

        private UpdateLeaveRequestCommandHandler UpdateHandler() =>
            new(_requests.Object, Mock.Of<ILeaveTypeRepository>(), Mock.Of<IMapper>(), _notifier.Object, _user.Object);

        // ---- approval ----

        [Fact]
        public async Task Approve_TakesDaysFromAllocation()
        {
            await ApprovalHandler().Handle(new ChangeLeaveRequestApprovalCommand { Id = 1, Approved = true }, default);

            _request.Approved.ShouldBe(true);
            _request.NumberOfDays.ShouldBe(5);
            _allocation.NumberOfDays.ShouldBe(5);
            _allocations.Verify(a => a.UpdateAsync(_allocation), Times.Once);
        }

        [Fact]
        public async Task Approve_WithoutEnoughDays_Throws_AndChangesNothing()
        {
            _allocation.NumberOfDays = 3;

            await Should.ThrowAsync<DomainException>(() =>
                ApprovalHandler().Handle(new ChangeLeaveRequestApprovalCommand { Id = 1, Approved = true }, default));

            _request.Approved.ShouldBeNull();
            _allocation.NumberOfDays.ShouldBe(3);
        }

        [Fact]
        public async Task Unapprove_GivesBackStoredDays()
        {
            _request.Approve(4);
            _allocation.NumberOfDays = 6;

            await ApprovalHandler().Handle(new ChangeLeaveRequestApprovalCommand { Id = 1, Approved = false }, default);

            _request.Approved.ShouldBe(false);
            _allocation.NumberOfDays.ShouldBe(10);   // the 4 stored days, not the recounted 5
        }

        [Fact]
        public async Task Reject_Pending_DoesNotTouchAllocation()
        {
            await ApprovalHandler().Handle(new ChangeLeaveRequestApprovalCommand { Id = 1, Approved = false }, default);

            _request.Approved.ShouldBe(false);
            _allocations.Verify(a => a.UpdateAsync(It.IsAny<LeaveAllocation>()), Times.Never);
        }

        [Fact]
        public async Task Approve_Cancelled_Throws()
        {
            _request.Cancel();
            await Should.ThrowAsync<BadRequestException>(() =>
                ApprovalHandler().Handle(new ChangeLeaveRequestApprovalCommand { Id = 1, Approved = true }, default));
        }

        [Fact]
        public async Task Approve_UnknownRequest_ThrowsNotFound()
        {
            await Should.ThrowAsync<NotFoundException>(() =>
                ApprovalHandler().Handle(new ChangeLeaveRequestApprovalCommand { Id = 99, Approved = true }, default));
        }

        // ---- cancel ----

        [Fact]
        public async Task Cancel_Approved_GivesDaysBack()
        {
            SignedInAs(Owner);
            _request.Approve(5);
            _allocation.NumberOfDays = 5;

            await CancelHandler().Handle(new CancelLeaveRequestCommand { Id = 1 }, default);

            _request.Cancelled.ShouldBeTrue();
            _allocation.NumberOfDays.ShouldBe(10);
        }

        [Fact]
        public async Task Cancel_Pending_DoesNotTouchAllocation()
        {
            SignedInAs(Owner);

            await CancelHandler().Handle(new CancelLeaveRequestCommand { Id = 1 }, default);

            _request.Cancelled.ShouldBeTrue();
            _allocations.Verify(a => a.UpdateAsync(It.IsAny<LeaveAllocation>()), Times.Never);
        }

        [Fact]
        public async Task Cancel_SomeoneElsesRequest_IsForbidden()
        {
            SignedInAs(OtherEmployee);

            await Should.ThrowAsync<ForbiddenException>(() =>
                CancelHandler().Handle(new CancelLeaveRequestCommand { Id = 1 }, default));

            _request.Cancelled.ShouldBeFalse();
        }

        [Fact]
        public async Task Cancel_ByAdministrator_IsAllowed()
        {
            SignedInAs("admin-1", admin: true);

            await CancelHandler().Handle(new CancelLeaveRequestCommand { Id = 1 }, default);

            _request.Cancelled.ShouldBeTrue();
        }

        [Fact]
        public async Task Cancel_Twice_Throws_AndGivesNothingBack()
        {
            SignedInAs(Owner);
            _request.Approve(5);
            _allocation.NumberOfDays = 5;
            _request.Cancel();

            await Should.ThrowAsync<DomainException>(() =>
                CancelHandler().Handle(new CancelLeaveRequestCommand { Id = 1 }, default));

            _allocation.NumberOfDays.ShouldBe(5);
        }

        // ---- update ----

        [Fact]
        public async Task Update_SomeoneElsesRequest_IsForbidden()
        {
            SignedInAs(OtherEmployee);

            await Should.ThrowAsync<ForbiddenException>(() => UpdateHandler().Handle(new UpdateLeaveRequestCommand
            {
                Id = 1, StartDate = new DateTime(2026, 4, 1), EndDate = new DateTime(2026, 4, 2), LeaveTypeId = 1
            }, default));
        }

        [Fact]
        public async Task Update_ApprovedRequest_Throws()
        {
            SignedInAs(Owner);
            _request.Approve(5);

            await Should.ThrowAsync<DomainException>(() => UpdateHandler().Handle(new UpdateLeaveRequestCommand
            {
                Id = 1, StartDate = new DateTime(2026, 4, 1), EndDate = new DateTime(2026, 4, 2), LeaveTypeId = 1
            }, default));
        }

        [Fact]
        public async Task Update_OwnPendingRequest_ChangesDates_AndNotifies()
        {
            SignedInAs(Owner);

            await UpdateHandler().Handle(new UpdateLeaveRequestCommand
            {
                Id = 1, StartDate = new DateTime(2026, 4, 1), EndDate = new DateTime(2026, 4, 2), LeaveTypeId = 1
            }, default);

            _request.StartDate.ShouldBe(new DateTime(2026, 4, 1));
            _requests.Verify(r => r.UpdateAsync(_request), Times.Once);
            _notifier.Verify(n => n.NotifyEmployeeAsync(_request, It.IsAny<string>(), It.IsAny<string>()), Times.Once);
        }
    }
}

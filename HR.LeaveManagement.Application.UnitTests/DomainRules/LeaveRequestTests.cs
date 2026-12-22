using HR.LeaveManagement.Domain;
using HR.LeaveManagement.Domain.Exceptions;
using Shouldly;

namespace HR.LeaveManagement.Application.UnitTests.DomainRules
{
    public class LeaveRequestTests
    {
        private static LeaveRequest Pending() => new()
        {
            Id = 1,
            StartDate = new DateTime(2026, 3, 2),
            EndDate = new DateTime(2026, 3, 6),
            LeaveTypeId = 1,
            RequestingEmployeeId = "emp-1"
        };

        [Fact]
        public void Approve_StoresDaysTaken()
        {
            var request = Pending();
            request.Approve(5);
            request.Approved.ShouldBe(true);
            request.NumberOfDays.ShouldBe(5);
            request.DaysToGiveBack.ShouldBe(5);
        }

        [Fact]
        public void Approve_Twice_Throws()
        {
            var request = Pending();
            request.Approve(5);
            Should.Throw<DomainException>(() => request.Approve(5));
        }

        [Fact]
        public void Approve_Cancelled_Throws()
        {
            var request = Pending();
            request.Cancel();
            Should.Throw<DomainException>(() => request.Approve(5));
        }

        [Fact]
        public void Reject_ClearsDaysTaken()
        {
            var request = Pending();
            request.Approve(5);
            request.Reject();
            request.Approved.ShouldBe(false);
            request.NumberOfDays.ShouldBeNull();
        }

        [Fact]
        public void Cancel_Twice_Throws()
        {
            var request = Pending();
            request.Cancel();
            Should.Throw<DomainException>(() => request.Cancel());
        }

        [Fact]
        public void DaysToGiveBack_IsZero_WhenNotApproved()
        {
            Pending().DaysToGiveBack.ShouldBe(0);
        }

        [Fact]
        public void DaysToGiveBack_IsNull_ForOldApprovedRequestWithoutStoredDays()
        {
            var request = Pending();
            request.Approved = true;   // approved before NumberOfDays was stored
            request.DaysToGiveBack.ShouldBeNull();
        }

        [Fact]
        public void ChangeDetails_OnPending_Updates()
        {
            var request = Pending();
            request.ChangeDetails(new DateTime(2026, 4, 1), new DateTime(2026, 4, 3), 2, "moved");
            request.StartDate.ShouldBe(new DateTime(2026, 4, 1));
            request.LeaveTypeId.ShouldBe(2);
            request.RequestComments.ShouldBe("moved");
        }

        [Fact]
        public void ChangeDetails_OnApproved_Throws()
        {
            var request = Pending();
            request.Approve(5);
            Should.Throw<DomainException>(() =>
                request.ChangeDetails(new DateTime(2026, 4, 1), new DateTime(2026, 4, 3), 1, null));
        }

        [Fact]
        public void ChangeDetails_EndBeforeStart_Throws()
        {
            Should.Throw<DomainException>(() =>
                Pending().ChangeDetails(new DateTime(2026, 4, 3), new DateTime(2026, 4, 1), 1, null));
        }

        [Theory]
        [InlineData("emp-1", true)]
        [InlineData("emp-2", false)]
        [InlineData(null, false)]
        [InlineData("", false)]
        public void IsOwnedBy(string? employeeId, bool expected)
        {
            Pending().IsOwnedBy(employeeId).ShouldBe(expected);
        }
    }

    public class LeaveAllocationTests
    {
        [Fact]
        public void Deduct_ReducesBalance()
        {
            var allocation = new LeaveAllocation { NumberOfDays = 10 };
            allocation.Deduct(4);
            allocation.NumberOfDays.ShouldBe(6);
        }

        [Fact]
        public void Deduct_MoreThanBalance_Throws()
        {
            var allocation = new LeaveAllocation { NumberOfDays = 3 };
            Should.Throw<DomainException>(() => allocation.Deduct(4));
            allocation.NumberOfDays.ShouldBe(3);
        }

        [Fact]
        public void GiveBack_IncreasesBalance()
        {
            var allocation = new LeaveAllocation { NumberOfDays = 3 };
            allocation.GiveBack(2);
            allocation.NumberOfDays.ShouldBe(5);
        }

        [Fact]
        public void NegativeDays_Throw()
        {
            var allocation = new LeaveAllocation { NumberOfDays = 3 };
            Should.Throw<DomainException>(() => allocation.Deduct(-1));
            Should.Throw<DomainException>(() => allocation.GiveBack(-1));
        }
    }
}

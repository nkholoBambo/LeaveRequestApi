using LeaveRequestApi.Models;
using LeaveRequestApi.Repositories;
using LeaveRequestApi.Tests.Helpers;
using Microsoft.EntityFrameworkCore;
using Xunit;

namespace LeaveRequestApi.Tests.Repositories;

public class LeaveRepositoryTests
{
    // 1. GetRequestsAsync (8 filter combinations, asserted in order)
    [Theory]
    [InlineData(null, null, new[] { 1, 2, 3, 4, 5 })] // No filters -> all 5 seeded requests in order
    [InlineData(1, null, new[] { 1, 2, 3 })] // Filter by employee 1 -> only employee 1's requests
    [InlineData(2, null, new[] { 4, 5 })] // Filter by employee 2 -> only employee 2's requests
    [InlineData(null, LeaveStatus.Pending, new[] { 1, 4 })] // Filter by Pending -> pending requests across employees
    [InlineData(1, LeaveStatus.Approved, new[] { 2 })] // Employee 1 + Approved -> only request 2 matches both
    [InlineData(99, null, new int[0])] // Non-existent employee -> empty result
    [InlineData(null, LeaveStatus.Rejected, new[] { 3 })] // Rejected across all employees -> only request 3
    [InlineData(2, LeaveStatus.Rejected, new int[0])] // Employee 2 has no Rejected request -> empty result
    public async Task GetRequestsAsync_AppliesFiltersAsExpected(
        int? employeeId,
        LeaveStatus? status,
        int[] expectedIds)
    {
        using var db = TestDatabase.CreateSeeded();
        using var context = db.CreateContext();
        var repository = new LeaveRepository(context);

        var results = await repository.GetRequestsAsync(employeeId, status);
        var actualIds = results.Select(r => r.LeaveRequestId).ToArray();

        Assert.Equal(expectedIds, actualIds);
    }

    // 2. EmployeeExistsAsync (employee 1 -> true, employee 3 -> false)
    [Theory]
    [InlineData(1, true)]
    [InlineData(3, false)]
    public async Task EmployeeExistsAsync_ReturnsExpectedResult(int employeeId, bool expected)
    {
        using var db = TestDatabase.CreateSeeded();
        using var context = db.CreateContext();
        var repository = new LeaveRepository(context);

        var exists = await repository.EmployeeExistsAsync(employeeId);

        Assert.Equal(expected, exists);
    }

    // 3. GetBalanceAsync (employee 1 -> 5 remaining days, employee 2 -> null)
    [Fact]
    public async Task GetBalanceAsync_WhenEmployeeHasBalance_ReturnsBalanceWithRemainingDays()
    {
        using var db = TestDatabase.CreateSeeded();
        using var context = db.CreateContext();
        var repository = new LeaveRepository(context);

        var balance = await repository.GetBalanceAsync(1);

        Assert.NotNull(balance);
        Assert.Equal(5, balance.RemainingLeaveDays);
    }

    [Fact]
    public async Task GetBalanceAsync_WhenEmployeeHasNoBalance_ReturnsNull()
    {
        using var db = TestDatabase.CreateSeeded();
        using var context = db.CreateContext();
        var repository = new LeaveRepository(context);

        var balance = await repository.GetBalanceAsync(2);

        Assert.Null(balance);
    }

    // 4. GetRequestsByEmployeeAsync (sorted ID sets for employees 1, 2, and 3)
    [Theory]
    [InlineData(1, new[] { 1, 2, 3 })]
    [InlineData(2, new[] { 4, 5 })]
    [InlineData(3, new int[0])]
    public async Task GetRequestsByEmployeeAsync_ReturnsExpectedRequestIds(int employeeId, int[] expectedIds)
    {
        using var db = TestDatabase.CreateSeeded();
        using var context = db.CreateContext();
        var repository = new LeaveRepository(context);

        var requests = await repository.GetRequestsByEmployeeAsync(employeeId);
        var actualSortedIds = requests.Select(r => r.LeaveRequestId).OrderBy(id => id).ToArray();

        Assert.Equal(expectedIds.OrderBy(id => id).ToArray(), actualSortedIds);
    }

    // 5. GetRequestByIdAsync (id 3 -> request 3, id 999 -> null)
    [Fact]
    public async Task GetRequestByIdAsync_WhenRequestExists_ReturnsMatchingRequest()
    {
        using var db = TestDatabase.CreateSeeded();
        using var context = db.CreateContext();
        var repository = new LeaveRepository(context);

        var request = await repository.GetRequestByIdAsync(3);

        Assert.NotNull(request);
        Assert.Equal(3, request.LeaveRequestId);
        Assert.Equal(1, request.EmployeeId);
        Assert.Equal(LeaveStatus.Rejected, request.Status);
    }

    [Fact]
    public async Task GetRequestByIdAsync_WhenRequestDoesNotExist_ReturnsNull()
    {
        using var db = TestDatabase.CreateSeeded();
        using var context = db.CreateContext();
        var repository = new LeaveRepository(context);

        var request = await repository.GetRequestByIdAsync(999);

        Assert.Null(request);
    }

    // 6. AddRequestAsync (employee 1, 20 to 22 Dec -> ID > 5, persists across a new context)
    [Fact]
    public async Task AddRequestAsync_AssignsIdGreaterThanFiveAndPersistsAcrossNewContext()
    {
        using var db = TestDatabase.CreateSeeded();

        int createdId;
        var startDate = new DateOnly(2026, 12, 20);
        var endDate = new DateOnly(2026, 12, 22);

        using (var writeContext = db.CreateContext())
        {
            var repository = new LeaveRepository(writeContext);
            var newRequest = new LeaveRequest
            {
                EmployeeId = 1,
                StartDate = startDate,
                EndDate = endDate,
                Status = LeaveStatus.Pending
            };

            await repository.AddRequestAsync(newRequest);
            await repository.SaveChangesAsync();

            createdId = newRequest.LeaveRequestId;
            Assert.True(createdId > 5);
        }

        using var readContext = db.CreateContext();
        var saved = await readContext.LeaveRequests.FindAsync(createdId);

        Assert.NotNull(saved);
        Assert.Equal(1, saved.EmployeeId);
        Assert.Equal(startDate, saved.StartDate);
        Assert.Equal(endDate, saved.EndDate);
        Assert.Equal(LeaveStatus.Pending, saved.Status);
    }

    // 7. Unique balance index (second balance for employee 1 throws DbUpdateException on save)
    [Fact]
    public async Task AddDuplicateLeaveBalanceForSameEmployee_ThrowsDbUpdateException()
    {
        using var db = TestDatabase.CreateSeeded();
        using var context = db.CreateContext();

        context.LeaveBalances.Add(new LeaveBalance
        {
            EmployeeId = 1,
            RemainingLeaveDays = 3
        });

        await Assert.ThrowsAsync<DbUpdateException>(() => context.SaveChangesAsync());
    }

    // 8. Approve persists (request 1 -> Approved, balance 1 -> 2, read back via new context)
    [Fact]
    public async Task ApproveUpdate_PersistsRequestStatusAndBalanceAcrossNewContext()
    {
        using var db = TestDatabase.CreateSeeded();

        using (var writeContext = db.CreateContext())
        {
            var repository = new LeaveRepository(writeContext);
            var request = await repository.GetRequestByIdAsync(1);
            var balance = await repository.GetBalanceAsync(1);

            Assert.NotNull(request);
            Assert.NotNull(balance);

            request.Status = LeaveStatus.Approved;
            balance.RemainingLeaveDays = 2;

            await repository.SaveChangesAsync();
        }

        using var readContext = db.CreateContext();
        var updatedRequest = await readContext.LeaveRequests.FindAsync(1);
        var updatedBalance = await readContext.LeaveBalances.FirstOrDefaultAsync(b => b.EmployeeId == 1);

        Assert.NotNull(updatedRequest);
        Assert.NotNull(updatedBalance);
        Assert.Equal(LeaveStatus.Approved, updatedRequest.Status);
        Assert.Equal(2, updatedBalance.RemainingLeaveDays);
    }
}
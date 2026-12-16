using LeaveRequestApi.Data;
using LeaveRequestApi.Models;
using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;

namespace LeaveRequestApi.Tests.Helpers;

public sealed class TestDatabase : IDisposable
{
    private readonly SqliteConnection _connection;

    private TestDatabase(SqliteConnection connection)
    {
        _connection = connection;
        _connection.Open();

        using var context = CreateContext();
        context.Database.EnsureCreated();
    }

    public LeaveDbContext CreateContext()
    {
        var options = new DbContextOptionsBuilder<LeaveDbContext>()
            .UseSqlite(_connection)
            .Options;

        return new LeaveDbContext(options);
    }

    public static TestDatabase CreateSeeded()
    {
        var connection = new SqliteConnection("DataSource=:memory:");
        var db = new TestDatabase(connection);

        using var context = db.CreateContext();

        // Seed employees first so foreign keys on LeaveRequests and LeaveBalances are valid
        context.Employees.AddRange(
            new Employee { EmployeeId = 1 },
            new Employee { EmployeeId = 2 });

        context.LeaveBalances.Add(
            new LeaveBalance { EmployeeId = 1, RemainingLeaveDays = 5 });

        context.LeaveRequests.AddRange(
            new LeaveRequest
            {
                EmployeeId = 1,
                StartDate = new DateOnly(2026, 12, 1),
                EndDate = new DateOnly(2026, 12, 2),
                Status = LeaveStatus.Pending
            },
            new LeaveRequest
            {
                EmployeeId = 1,
                StartDate = new DateOnly(2026, 12, 5),
                EndDate = new DateOnly(2026, 12, 6),
                Status = LeaveStatus.Approved
            },
            new LeaveRequest
            {
                EmployeeId = 1,
                StartDate = new DateOnly(2026, 12, 10),
                EndDate = new DateOnly(2026, 12, 12),
                Status = LeaveStatus.Rejected
            },
            new LeaveRequest
            {
                EmployeeId = 2,
                StartDate = new DateOnly(2026, 12, 3),
                EndDate = new DateOnly(2026, 12, 4),
                Status = LeaveStatus.Pending
            },
            new LeaveRequest
            {
                EmployeeId = 2,
                StartDate = new DateOnly(2026, 12, 15),
                EndDate = new DateOnly(2026, 12, 16),
                Status = LeaveStatus.Approved
            });

        context.SaveChanges();

        return db;
    }

    public void Dispose()
    {
        _connection.Dispose();
    }
}
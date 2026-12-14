using LeaveRequestApi.Models;
using LeaveRequestApi.Repositories;

namespace LeaveRequestApi.Tests.Fakes;

public class FakeLeaveRepository : ILeaveRepository
{
    public HashSet<int> ExistingEmployeeIds { get; } = new();
    public List<LeaveBalance> Balances { get; } = new();
    public List<LeaveRequest> Requests { get; } = new();
    public List<LeaveRequest> SavedRequests { get; } = new();
    public int SaveChangesCallCount { get; private set; }

    public Task<bool> EmployeeExistsAsync(int employeeId)
    {
        return Task.FromResult(ExistingEmployeeIds.Contains(employeeId));
    }

    public Task<LeaveBalance?> GetBalanceAsync(int employeeId)
    {
        var balance = Balances.FirstOrDefault(b => b.EmployeeId == employeeId);
        return Task.FromResult(balance);
    }

    public Task AddRequestAsync(LeaveRequest leaveRequest)
    {
        SavedRequests.Add(leaveRequest);
        return Task.CompletedTask;
    }

    public Task<IEnumerable<LeaveRequest>> GetRequestsByEmployeeAsync(int employeeId)
    {
        IEnumerable<LeaveRequest> matchingRequests = Requests
            .Where(r => r.EmployeeId == employeeId)
            .ToList();

        return Task.FromResult(matchingRequests);
    }

    public Task<LeaveRequest?> GetRequestByIdAsync(int requestId)
    {
        var request = Requests.FirstOrDefault(r => r.LeaveRequestId == requestId);
        return Task.FromResult(request);
    }

    public Task SaveChangesAsync()
    {
        SaveChangesCallCount++;
        return Task.CompletedTask;
    }

    public Task<List<LeaveRequest>> GetRequestsAsync(int? employeeId, LeaveStatus? status)
    {
        var query = Requests.AsEnumerable();

        if (employeeId.HasValue)
        {
            query = query.Where(r => r.EmployeeId == employeeId.Value);
        }

        if (status.HasValue)
        {
            query = query.Where(r => r.Status == status.Value);
        }

        var results = query
            .OrderBy(r => r.LeaveRequestId)
            .ToList();

        return Task.FromResult(results);
    }
}
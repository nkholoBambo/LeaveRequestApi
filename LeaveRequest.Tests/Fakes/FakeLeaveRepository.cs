using LeaveRequestApi.Models;
using LeaveRequestApi.Repositories;

namespace LeaveRequestApi.Tests.Fakes;

public class FakeLeaveRepository : ILeaveRepository     
{
    public HashSet<int> ExistingEmployeeIds { get; } = new();
    public List<LeaveBalance> Balances { get; } = new();
    public List<LeaveRequest> SavedRequests { get; } = new();

    public Task<bool> EmployeeExistsAsync(int employeeId)
    {
        // Simulate checking if the employee exists in the repository
        return Task.FromResult(ExistingEmployeeIds.Contains(employeeId));
    }

    public Task<LeaveBalance?> GetBalanceAsync(int employeeId)
    {
        // Simulate retrieving the leave balance for the employee
        var balance = Balances.FirstOrDefault(b => b.EmployeeId == employeeId);
        return Task.FromResult(balance);
    }

    public Task AddRequestAsync(LeaveRequest leaveRequest)
    {
        // Simulate saving the leave request by adding it to the SavedRequests list
        SavedRequests.Add(leaveRequest);
        return Task.CompletedTask;
    }
}
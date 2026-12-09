using LeaveRequestApi.Models;

namespace LeaveRequestApi.Repositories;

public interface ILeaveRepository
{
    Task<bool> EmployeeExistsAsync(int employeeId);
    Task<LeaveBalance?> GetBalanceAsync(int employeeId);
    Task AddRequestAsync(LeaveRequest leaveRequest);
}
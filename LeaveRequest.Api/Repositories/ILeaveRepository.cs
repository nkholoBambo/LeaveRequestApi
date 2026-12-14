using LeaveRequestApi.Models;
using LeaveRequestApi.Repositories;

namespace LeaveRequestApi.Repositories;

public interface ILeaveRepository
{
    Task<bool> EmployeeExistsAsync(int employeeId);
    Task<LeaveBalance?> GetBalanceAsync(int employeeId);
    Task AddRequestAsync(LeaveRequest leaveRequest);
    Task<IEnumerable<LeaveRequest>> GetRequestsByEmployeeAsync(int employeeId);
    Task<LeaveRequest?> GetRequestByIdAsync(int requestId);
    Task SaveChangesAsync();
    Task<List<LeaveRequest>> GetRequestsAsync(int? employeeId, LeaveStatus? status);

}
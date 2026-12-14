using LeaveRequestApi.Models;
using LeaveRequestApi.Data;
using Microsoft.EntityFrameworkCore;

namespace LeaveRequestApi.Repositories
{
    public class LeaveRepository : ILeaveRepository
    {
        private readonly LeaveDbContext _context;

        public LeaveRepository(LeaveDbContext context)
        {
            _context = context;
        }
        public async Task AddRequestAsync(LeaveRequest leaveRequest)
        {
            await _context.LeaveRequests.AddAsync(leaveRequest);
            await _context.SaveChangesAsync();
        }

        public Task<bool> EmployeeExistsAsync(int employeeId)
        {
            return _context.Employees.AnyAsync(e => e.EmployeeId == employeeId);
        }

        public Task<LeaveBalance?> GetBalanceAsync(int employeeId)
        {
            return _context.LeaveBalances.FirstOrDefaultAsync(b => b.EmployeeId == employeeId);
        }

        public async Task<IEnumerable<LeaveRequest>> GetRequestsByEmployeeAsync(int employeeId)
        {
            return await _context.LeaveRequests
                .Where(r => r.EmployeeId == employeeId)
                .AsNoTracking()
                .ToListAsync();
        }

        public async Task<LeaveRequest?> GetRequestByIdAsync(int requestId)
        {
            return await _context.LeaveRequests
                .FirstOrDefaultAsync(r => r.LeaveRequestId == requestId);
        }

        public async Task SaveChangesAsync()
        {
            await _context.SaveChangesAsync();
        }


        public async Task<List<LeaveRequest>> GetRequestsAsync(int? employeeId, LeaveStatus? status)
        {
            var query = _context.LeaveRequests.AsQueryable();

            if (employeeId.HasValue)
            {
                query = query.Where(r => r.EmployeeId == employeeId.Value);
            }

            if (status.HasValue)
            {
                query = query.Where(r => r.Status == status.Value);
            }

            return await query
                .OrderBy(r => r.LeaveRequestId)
                .AsNoTracking()
                .ToListAsync();
        }
    }
}
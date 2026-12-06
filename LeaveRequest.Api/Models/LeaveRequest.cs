namespace LeaveRequestApi.Models
{
    public class LeaveRequest
    {
        public int LeaveRequestId { get; set; }
        public int EmployeeId { get; set; }
        public DateOnly StartDate { get; set; }
        public DateOnly EndDate { get; set; }
        public LeaveStatus Status { get; set; } = LeaveStatus.Pending;
        public Employee Employee { get; set; } = null!;
    }
}
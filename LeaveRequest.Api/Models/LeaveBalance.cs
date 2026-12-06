namespace LeaveRequestApi.Models
{
    public class LeaveBalance
    {
        public int LeaveBalanceId { get; set; }
        public int EmployeeId { get; set; }
        public int RemainingLeaveDays { get; set; }
        public Employee Employee { get; set; } = null!;
    }
}
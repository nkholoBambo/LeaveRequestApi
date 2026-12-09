namespace LeaveRequestApi.Dtos
{
    public class LeaveRequestResponse
    {
        public int LeaveRequestId { get; set; }
        public int EmployeeId { get; set; }
        public DateOnly StartDate { get; set; }
        public DateOnly EndDate { get; set; }
        public string Status { get; set; } = string.Empty;
    }
}
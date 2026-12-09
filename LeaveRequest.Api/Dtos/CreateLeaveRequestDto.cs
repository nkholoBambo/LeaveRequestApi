namespace LeaveRequestApi.Dtos
{
    public class CreateLeaveRequestDto
    {
        public int EmployeeId { get; set; }
        public DateOnly StartDate { get; set; }
        public DateOnly EndDate { get; set; }
    }
}
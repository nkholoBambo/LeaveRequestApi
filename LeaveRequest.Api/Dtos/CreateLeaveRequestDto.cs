using System.ComponentModel.DataAnnotations;

namespace LeaveRequestApi.Dtos;

public class CreateLeaveRequestDto
{
    [Range(1, int.MaxValue, ErrorMessage = "EmployeeId must be a positive number.")]
    public required int EmployeeId { get; set; }

    public required DateOnly StartDate { get; set; }

    public required DateOnly EndDate { get; set; }
}
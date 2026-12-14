using System.ComponentModel.DataAnnotations;
using LeaveRequestApi.Dtos;

namespace LeaveRequestApi.Tests;

public class CreateLeaveRequestDtoTests
{
    [Theory]
    [InlineData(0, false)]
    [InlineData(-5, false)]
    [InlineData(int.MinValue, false)]
    [InlineData(1, true)]
    public void EmployeeId_Validation_MatchesPositiveNumberRule(int employeeId, bool expectedIsValid)
    {
        var dto = new CreateLeaveRequestDto
        {
            EmployeeId = employeeId,
            StartDate = new DateOnly(2026, 12, 10),
            EndDate = new DateOnly(2026, 12, 12)
        };

        var results = new List<ValidationResult>();
        var context = new ValidationContext(dto);

        var isValid = Validator.TryValidateObject(dto, context, results, validateAllProperties: true);

        Assert.Equal(expectedIsValid, isValid);
    }
}
using LeaveRequestApi.Models;
using LeaveRequestApi.Services;

namespace LeaveRequestApi.Tests;

public class LeaveRulesTests
{
    [Theory]
    [InlineData("2026-12-01", "2026-12-01", 1)]
    [InlineData("2026-12-01", "2026-12-03", 3)]
    [InlineData("2026-12-28", "2027-01-02", 6)]
    [InlineData("2028-02-27", "2028-03-02", 5)]
    public void CountDays_ReturnsCorrectDayCount(string startDate, string endDate, int expectedDays)
    {
        var actualDays = LeaveRules.CountDays(DateOnly.Parse(startDate), DateOnly.Parse(endDate));
        Assert.Equal(expectedDays, actualDays);
    }

    [Fact]
    public void CountDays_ThrowsArgumentException_WhenEndDateIsEarlierThanStartDate()
    {
        Assert.Throws<ArgumentException>(() =>
            LeaveRules.CountDays(DateOnly.Parse("2026-12-03"), DateOnly.Parse("2026-12-01")));
    }

    [Theory]
    [InlineData(3, "2026-12-01", "2026-12-03", true)]
    [InlineData(2, "2026-12-01", "2026-12-03", false)]
    [InlineData(5, "2026-12-01", "2026-12-01", true)]
    [InlineData(0, "2026-12-01", "2026-12-01", false)]
    public void HasEnoughBalance_ReturnsCorrectResult(int remainingDays, string startDate, string endDate, bool expectedResult)
    {
        var actualResult = LeaveRules.HasEnoughBalance(remainingDays, DateOnly.Parse(startDate), DateOnly.Parse(endDate));
        Assert.Equal(expectedResult, actualResult);
    }

    [Theory]
    [InlineData("2026-12-01", "2026-12-03", "2026-12-03", "2026-12-05", true)]
    [InlineData("2026-12-01", "2026-12-03", "2026-12-04", "2026-12-06", false)]
    [InlineData("2026-12-01", "2026-12-03", "2026-11-29", "2026-12-01", true)]
    [InlineData("2026-12-01", "2026-12-03", "2026-11-30", "2026-11-30", false)]
    [InlineData("2026-12-01", "2026-12-03", "2026-11-30", "2026-12-05", true)]
    [InlineData("2026-12-01", "2026-12-03", "2026-12-01", "2026-12-03", true)]
    [InlineData("2026-12-01", "2026-12-03", "2026-12-02", "2026-12-02", true)]
    public void Overlaps_ReturnsExpectedResult(string startA, string endA, string startB, string endB, bool expected)
    {
        var actual = LeaveRules.Overlaps(
            DateOnly.Parse(startA),
            DateOnly.Parse(endA),
            DateOnly.Parse(startB),
            DateOnly.Parse(endB));

        Assert.Equal(expected, actual);
    }

    [Theory]
    [InlineData(LeaveStatus.Pending, true)]
    [InlineData(LeaveStatus.Approved, true)]
    [InlineData(LeaveStatus.Rejected, false)]
    public void HasOverlap_ReturnsExpectedResult_ForExistingRequestStatus(LeaveStatus existingStatus, bool expected)
    {
        var existingRequests = new List<LeaveRequest>
        {
            new LeaveRequest
            {
                StartDate = new DateOnly(2026, 12, 1),
                EndDate = new DateOnly(2026, 12, 3),
                Status = existingStatus
            }
        };

        var newStartDate = new DateOnly(2026, 12, 2);
        var newEndDate = new DateOnly(2026, 12, 4);

        var actual = LeaveRules.HasOverlap(existingRequests, newStartDate, newEndDate);

        Assert.Equal(expected, actual);
    }

    [Fact]
    public void HasOverlap_ReturnsFalse_WhenThereAreNoExistingRequests()
    {
        var existingRequests = new List<LeaveRequest>();
        var newStartDate = new DateOnly(2026, 12, 2);
        var newEndDate = new DateOnly(2026, 12, 4);

        var actual = LeaveRules.HasOverlap(existingRequests, newStartDate, newEndDate);

        Assert.False(actual);
    }

    [Theory]
    [InlineData(LeaveStatus.Pending, true)]
    [InlineData(LeaveStatus.Approved, false)]
    [InlineData(LeaveStatus.Rejected, false)]
    public void CanBeDecided_ReturnsExpectedResult_ForStatus(LeaveStatus status, bool expected)
    {
        var actual = LeaveRules.CanBeDecided(status);

        Assert.Equal(expected, actual);
    }

}
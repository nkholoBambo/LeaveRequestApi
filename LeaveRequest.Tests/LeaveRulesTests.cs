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
}
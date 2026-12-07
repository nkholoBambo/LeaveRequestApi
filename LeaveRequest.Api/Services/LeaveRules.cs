namespace LeaveRequestApi.Services
{
    public static class LeaveRules
    {
        public static int CountDays(DateOnly startDate, DateOnly endDate)
        {
            if (endDate < startDate)
            {
                throw new ArgumentException("End date cannot be earlier than start date.");
            }
            return endDate.DayNumber - startDate.DayNumber + 1; // +1 to include both start and end dates
        }

        public static bool HasEnoughBalance(int remainingDays, DateOnly startDate, DateOnly endDate)
        {
            int requestedDays = CountDays(startDate, endDate);
            return requestedDays <= remainingDays;
        }
    }
}
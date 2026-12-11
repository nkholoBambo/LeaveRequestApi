using LeaveRequestApi.Models;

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

        public static bool Overlaps(DateOnly startA, DateOnly endA, DateOnly startB, DateOnly endB)
        {
            return startA <= endB && startB <= endA;
        }

        public static bool HasOverlap(IEnumerable<LeaveRequest> existingRequests, DateOnly startDate, DateOnly endDate)
        {
            foreach (var request in existingRequests)
            {
                if (request.Status == LeaveStatus.Approved || request.Status == LeaveStatus.Pending)
                {
                    if (Overlaps(request.StartDate, request.EndDate, startDate, endDate))
                    {
                        return true;
                    }
                }
            }
            return false;
        }

        public static bool CanBeDecided(LeaveStatus status)
        {
            return status == LeaveStatus.Pending;
        }
    }
}
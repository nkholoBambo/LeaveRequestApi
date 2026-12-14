using System.Text.Json.Serialization;

namespace LeaveRequestApi.Models
{
    [JsonConverter(typeof(JsonStringEnumConverter))]
    public enum LeaveStatus
    {
        Pending,
        Approved,
        Rejected
    }
}
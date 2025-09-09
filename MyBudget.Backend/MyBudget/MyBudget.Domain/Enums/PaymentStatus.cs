using System.Runtime.Serialization;
using System.Text.Json.Serialization;

namespace MyBudget.Domain.Enums
{
    [JsonConverter(typeof(JsonStringEnumConverter))]
    public enum PaymentStatus
    {
        [EnumMember(Value = "Unpaid")]
        Unpaid = 0,

        [EnumMember(Value = "Paid")]
        Paid = 1
    }
}

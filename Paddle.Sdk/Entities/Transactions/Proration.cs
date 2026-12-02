using System.Text.Json.Serialization;
using Paddle.Sdk.Entities.Shared;

namespace Paddle.Sdk.Entities.Transactions;

public class Proration {
    public required string Rate { get; set; }

    [JsonPropertyName("billing_period")]
    public required BillingPeriod BillingPeriod { get; set; }
}

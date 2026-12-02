using System.Text.Json.Serialization;

namespace Paddle.Sdk.Entities.Customers;

public class PortalSubscription {
    public required string Id { get; set; }

    [JsonPropertyName("cancel_subscription")]
    public required string CancelSubscription { get; set; }

    [JsonPropertyName("update_subscription_payment_method")]
    public required string UpdateSubscriptionPaymentMethod { get; set; }
}

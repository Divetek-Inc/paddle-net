using System.Text.Json.Serialization;

namespace Paddle.Sdk.Entities.Customers;

public class CustomerAuthToken {
    [JsonPropertyName("customer_auth_token")]
    public required string AuthToken { get; set; }

    [JsonPropertyName("expires_at")]
    public DateTimeOffset? ExpiresAt { get; set; }
}

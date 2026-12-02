using System.Text.Json.Serialization;
using Paddle.Sdk.Entities.Prices;

namespace Paddle.Sdk.Dto.Prices;

public class PriceCreate : PriceBase {
    [JsonPropertyName("product_id")]
    public override required string ProductId { get; set; }

    public override required string Description { get; set; }

    [JsonPropertyName("unit_price")]
    public override required UnitPrice UnitPrice { get; set; }
}

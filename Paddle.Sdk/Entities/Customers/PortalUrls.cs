namespace Paddle.Sdk.Entities.Customers;

public class PortalUrls {
    public required PortalGeneralUrls General { get; set; }

    public List<PortalSubscription> Subscriptions { get; set; } = [];
}

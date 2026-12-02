using System.Diagnostics.CodeAnalysis;

namespace Paddle.Sdk.Entities.Customers;

public class CustomerBase : PaddleBaseEntity {
    [DisallowNull]
    public virtual string? Email { get; set; }

    public string? Name { get; set; }

    public string Locale { get; set; } = "en";
}

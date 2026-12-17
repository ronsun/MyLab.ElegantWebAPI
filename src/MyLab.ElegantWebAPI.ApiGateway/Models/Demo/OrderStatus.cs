namespace MyLab.ElegantWebAPI.ApiGateway.Models.Demo;

/// <summary>
/// Lifecycle status of an order, sent as an integer.
/// Statuses are flags, so they can be combined with bitwise OR, such as <c>Paid | Shipped</c> (<c>6</c>).
/// </summary>
[Flags]
public enum OrderStatus
{
    /// <summary>
    /// Created and waiting for payment.
    /// Unpaid orders are cancelled after **24 hours**, see the *cancellation policy*.
    /// </summary>
    Pending = 1,

    /// <summary>
    /// Paid and waiting for shipment.
    /// A refund moves the order back to <see cref="Pending"/>.
    /// Accepted payment methods:
    /// - Credit card
    /// - Bank transfer
    /// </summary>
    Paid = 2,

    /// <summary>
    /// Handed over to the carrier, usually together with <see cref="Paid"/>.  
    /// Check it with a bitwise test rather than equality:
    /// ```csharp
    /// var status = OrderStatus.Paid | OrderStatus.Shipped;
    /// if (status.HasFlag(OrderStatus.Shipped))
    /// {
    ///     NotifyCustomer();
    /// }
    /// ```
    /// See <see href="https://learn.microsoft.com/dotnet/api/system.flagsattribute">FlagsAttribute</see> for how flags combine.
    /// </summary>
    Shipped = 4,
}

namespace MyLab.ElegantWebAPI.ApiGateway.Models.Demo;

/// <summary>
/// Lifecycle status of an order, sent as an integer.
/// An order is in exactly one status at a time. The values are flags only so that a set of statuses can be matched with bitwise OR,
/// such as <c>Paid | Shipped</c> (<c>6</c>) for every order that has been paid.
/// </summary>
[Flags]
public enum OrderStatus
{
    /// <summary>
    /// Placed and waiting for payment.\
    /// Moves to <see cref="Paid"/> once the payment is confirmed. Orders left unpaid for **24 hours** *expire*.
    /// </summary>
    Pending = 1,

    /// <summary>
    /// The payment is confirmed and the order is being packed.
    /// Accepted payment methods:
    /// - Credit card
    /// - Bank transfer
    /// </summary>
    Paid = 2,

    /// <summary>
    /// Handed over to the carrier. This is the final status.\
    /// To find out whether an order has been paid, match its status against a set rather than comparing it with <c>Paid</c> alone:
    /// ```csharp
    /// var paidStatuses = OrderStatus.Paid | OrderStatus.Shipped;
    /// if (paidStatuses.HasFlag(order.Status))
    /// {
    ///     IssueInvoice(order);
    /// }
    /// ```
    /// See <see href="https://learn.microsoft.com/dotnet/api/system.flagsattribute">FlagsAttribute</see> for how flags combine.
    /// </summary>
    Shipped = 4,
}

namespace MyLab.ElegantWebAPI.ApiGateway.Models.Demo;

/// <summary>
/// Channel an order was placed through.
/// </summary>
public enum SalesChannel
{
    /// <summary>
    /// Website.
    /// </summary>
    Web = 1,

    /// <summary>
    /// Mobile app.
    /// </summary>
    MobileApp = 2,

    /// <summary>
    /// Physical store.
    /// </summary>
    Store = 3,
}

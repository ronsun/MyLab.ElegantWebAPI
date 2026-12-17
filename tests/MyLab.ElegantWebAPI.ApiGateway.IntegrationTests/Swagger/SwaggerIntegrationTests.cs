using System.Net;
using System.Text.Json;
using Microsoft.AspNetCore.Mvc.Testing;

namespace MyLab.ElegantWebAPI.ApiGateway.IntegrationTests.Swagger;

public sealed class SwaggerIntegrationTests
{
    // WebApplicationFactory runs the app in the Development environment, where Swagger is enabled.
    [Test]
    public async Task SwaggerDocument_InDevelopment_ReturnsOk()
    {
        // Arrange
        await using var factory = new WebApplicationFactory<Program>();
        using var client = factory.CreateClient();

        // Act
        using var response = await client.GetAsync("/swagger/v1/swagger.json");

        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.OK);
    }

    [Test]
    public async Task EnumSchema_InSwaggerDocument_DescribesEachMemberWithValueNameAndSummary()
    {
        // Arrange
        await using var factory = new WebApplicationFactory<Program>();
        using var client = factory.CreateClient();

        // Act
        using var document = JsonDocument.Parse(await client.GetStringAsync("/swagger/v1/swagger.json"));

        // Assert
        var schema = document.RootElement.GetProperty("components").GetProperty("schemas").GetProperty("OrderStatus");

        // The wire format must stay integers; only the description is enriched.
        schema.GetProperty("type").GetString().Should().Be("integer");
        schema.GetProperty("description").GetString().Should().Be(
            "Lifecycle status of an order, sent as an integer.\n" +
            "Statuses are flags, so they can be combined with bitwise OR, such as `Paid | Shipped` (`6`).\n\n" +
            "- `1` = Pending  \n" +
            "    Created and waiting for payment.\n" +
            "    Unpaid orders are cancelled after **24 hours**.  \n" +
            "- `2` = Paid  \n" +
            "    Paid and waiting for shipment.\n" +
            "    \n" +
            "    A refund moves the order back to MyLab.ElegantWebAPI.ApiGateway.Models.Demo.OrderStatus.Pending.  \n" +
            "- `4` = Shipped  \n" +
            "    Handed over to the carrier, usually together with MyLab.ElegantWebAPI.ApiGateway.Models.Demo.OrderStatus.Paid.\n" +
            "    \n" +
            "    Check it with `status.HasFlag(OrderStatus.Shipped)` rather than `status == OrderStatus.Shipped`.\n" +
            "    See [FlagsAttribute](https://learn.microsoft.com/dotnet/api/system.flagsattribute) for how flags combine.");
    }
}

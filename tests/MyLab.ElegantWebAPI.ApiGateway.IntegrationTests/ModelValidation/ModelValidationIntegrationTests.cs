using System.Net;
using System.Net.Http.Json;
using System.Text.Json;
using Microsoft.AspNetCore.Mvc.Testing;
using MyLab.ElegantWebAPI.ApiGateway.Constants;

namespace MyLab.ElegantWebAPI.ApiGateway.IntegrationTests.ModelValidation;

public sealed class ModelValidationIntegrationTests
{
    private const string Url = "/api/v1/Demo/AdvancedModelValidation";

    [Test]
    public async Task ValidRequest_ReturnsOk()
    {
        // Arrange
        await using var factory = new WebApplicationFactory<Program>();
        using var client = factory.CreateClient();

        // Act
        using var response = await client.PostAsJsonAsync(Url, new { quantity = 1, discountPercent = 100, priceAdjustment = -12345.67m, startDate = "2026-01-01", endDate = "2026-01-31" });

        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.OK);
    }

    [Test]
    public async Task OptionalFieldsOmitted_ReturnsOk()
    {
        // Arrange
        await using var factory = new WebApplicationFactory<Program>();
        using var client = factory.CreateClient();

        // Act
        using var response = await client.PostAsJsonAsync(Url, new { quantity = 1, priceAdjustment = -12345.67m, startDate = "2026-01-01", endDate = "2026-01-31" });

        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.OK);
    }

    [Test]
    public async Task RequiredFieldOmitted_ReturnsBadRequestWithRequiredError()
    {
        // Arrange
        await using var factory = new WebApplicationFactory<Program>();
        using var client = factory.CreateClient();

        // Act
        using var response = await client.PostAsJsonAsync(Url, new { startDate = "2026-01-01", endDate = "2026-01-31" });

        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.BadRequest);
        var body = await response.Content.ReadFromJsonAsync<JsonElement>();
        body.GetProperty("status").GetString().Should().Be(ApiResponseStatus.InvalidModel);
        GetErrorFields(body).Should().BeEquivalentTo("Quantity");
    }

    [Test]
    public async Task InvalidAttributes_ReturnsBadRequestWithFieldErrors()
    {
        // Arrange
        await using var factory = new WebApplicationFactory<Program>();
        using var client = factory.CreateClient();

        // Act
        using var response = await client.PostAsJsonAsync(Url, new { quantity = 101, discountPercent = 101, priceAdjustment = 1.234m, startDate = "2026-01-01", endDate = "2026-01-31" });

        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.BadRequest);
        var body = await response.Content.ReadFromJsonAsync<JsonElement>();
        body.GetProperty("status").GetString().Should().Be(ApiResponseStatus.InvalidModel);
        GetErrorFields(body).Should().BeEquivalentTo("Quantity", "DiscountPercent", "PriceAdjustment");
    }

    [Test]
    public async Task EndDateNotAfterStartDate_ReturnsBadRequestWithCrossFieldError()
    {
        // Arrange
        await using var factory = new WebApplicationFactory<Program>();
        using var client = factory.CreateClient();

        // Act
        using var response = await client.PostAsJsonAsync(Url, new { quantity = 1, priceAdjustment = -12345.67m, startDate = "2026-01-31", endDate = "2026-01-01" });

        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.BadRequest);
        var body = await response.Content.ReadFromJsonAsync<JsonElement>();
        body.GetProperty("status").GetString().Should().Be(ApiResponseStatus.InvalidModel);
        GetErrorFields(body).Should().BeEquivalentTo("EndDate");
    }

    [Test]
    public async Task InvalidAttributesAndDates_ReturnsOnlyFieldErrors()
    {
        // Arrange
        await using var factory = new WebApplicationFactory<Program>();
        using var client = factory.CreateClient();

        // Act
        using var response = await client.PostAsJsonAsync(Url, new { quantity = 0, priceAdjustment = -12345.67m, startDate = "2026-01-31", endDate = "2026-01-01" });

        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.BadRequest);
        var body = await response.Content.ReadFromJsonAsync<JsonElement>();
        GetErrorFields(body).Should().BeEquivalentTo("Quantity");
    }

    private static IEnumerable<string> GetErrorFields(JsonElement body)
    {
        return body.GetProperty("data").EnumerateObject().Select(property => property.Name).ToList();
    }
}

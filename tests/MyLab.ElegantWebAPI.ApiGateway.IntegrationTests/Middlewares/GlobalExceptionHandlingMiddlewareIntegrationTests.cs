using System.Net;
using System.Net.Http.Json;
using System.Text.Json;
using Microsoft.AspNetCore.Mvc.Testing;
using MyLab.ElegantWebAPI.ApiGateway.Constants;

namespace MyLab.ElegantWebAPI.ApiGateway.IntegrationTests.Middlewares;

public sealed class GlobalExceptionHandlingMiddlewareIntegrationTests
{
    [Test]
    public async Task UnhandledActionException_ReturnsInternalServerErrorApiResponse()
    {
        // Arrange
        await using var factory = new WebApplicationFactory<Program>();
        using var client = factory.CreateClient();

        // Act
        using var response = await client.GetAsync("/api/v1/Demo/GlobalException?throwException=true");

        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.InternalServerError);
        var body = await response.Content.ReadFromJsonAsync<JsonElement>();
        body.GetProperty("status").GetString().Should().Be(ApiResponseStatus.UnexpectedException);
    }
}

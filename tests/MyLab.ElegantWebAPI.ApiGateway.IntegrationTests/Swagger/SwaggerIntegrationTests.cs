using System.Net;
using System.Text.Json;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.Extensions.Hosting;

namespace MyLab.ElegantWebAPI.ApiGateway.IntegrationTests.Swagger;

public sealed class SwaggerIntegrationTests
{
    [Test]
    public async Task SwaggerDocument_OutsideDevelopment_IsNotExposed()
    {
        // Arrange
        await using var factory = new WebApplicationFactory<Program>()
            .WithWebHostBuilder(builder => builder.UseEnvironment(Environments.Production));
        using var client = factory.CreateClient();

        // Act
        using var response = await client.GetAsync("/swagger/v1/swagger.json");

        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.NotFound);
    }

    // WebApplicationFactory runs the app in the Development environment, where Swagger is enabled.
    [Test]
    public async Task EnumSchema_InSwaggerDocument_ListsEveryMemberInsideTheDescription()
    {
        // Arrange
        await using var factory = new WebApplicationFactory<Program>();
        using var client = factory.CreateClient();

        // Act
        using var document = JsonDocument.Parse(await client.GetStringAsync("/swagger/v1/swagger.json"));

        // Assert
        var schema = document.RootElement.GetProperty("components").GetProperty("schemas").GetProperty("OrderStatus");

        // The contract and the values behind the Swagger UI dropdown stay as Swashbuckle generates them.
        schema.GetProperty("type").GetString().Should().Be("integer");
        schema.GetProperty("enum").EnumerateArray().Select(value => value.GetInt32()).Should().Equal(1, 2, 4);

        // The enum's own summary comes first, then one list item per member in declaration order.
        var description = schema.GetProperty("description").GetString()!;
        description.Should().StartWith("Lifecycle status of an order");
        var memberHeaders = new[] { "- `1` = Pending", "- `2` = Paid", "- `4` = Shipped" };
        memberHeaders.Select(header => description.IndexOf(header, StringComparison.Ordinal))
            .Should().NotContain(-1).And.BeInAscendingOrder();

        // Every summary line is indented, so a multi-line summary stays inside its member's list item.
        var memberList = description[description.IndexOf(memberHeaders[0], StringComparison.Ordinal)..];
        var lines = memberList.ReplaceLineEndings("\n").Split('\n');
        var summaryLines = lines.Where(line => line.Length > 0 && !line.StartsWith("- `"));
        summaryLines.Should().NotBeEmpty().And.OnlyContain(line => line.StartsWith("  "));

        // Summaries are humanized: XML tags such as <see cref> become plain text.
        description.Should().Contain("Moves to MyLab.ElegantWebAPI.ApiGateway.Models.Demo.OrderStatus.Paid").And.NotContain("<see");
    }

    [Test]
    public async Task EnumQueryParameters_InSwaggerDocument_OnlyNonFlagsEnumValueIsSingleSelect()
    {
        // Arrange
        await using var factory = new WebApplicationFactory<Program>();
        using var client = factory.CreateClient();

        // Act
        using var document = JsonDocument.Parse(await client.GetStringAsync("/swagger/v1/swagger.json"));

        // Assert
        var parameters = document.RootElement.GetProperty("paths").GetProperty("/api/v1/Demo/EnumDocumentation")
            .GetProperty("get").GetProperty("parameters").EnumerateArray()
            .ToDictionary(parameter => parameter.GetProperty("name").GetString()!);

        // A flags enum taken as one value becomes a multi-select list, sent as status=2&status=4 and bound to their bitwise OR.
        parameters["status"].GetProperty("schema").GetProperty("type").GetString().Should().Be("array");
        parameters["status"].GetProperty("schema").GetProperty("items").GetProperty("$ref").GetString().Should().Be("#/components/schemas/OrderStatus");

        // Collections are already multi-select lists, sent as repeated values such as salesChannels=1&salesChannels=3.
        parameters["statuses"].GetProperty("schema").GetProperty("type").GetString().Should().Be("array");
        parameters["salesChannels"].GetProperty("schema").GetProperty("type").GetString().Should().Be("array");

        // A non-flags enum taken as one value stays a single-select list.
        parameters["salesChannel"].GetProperty("schema").GetProperty("$ref").GetString().Should().Be("#/components/schemas/SalesChannel");
    }

    // The documentation is only honest if the values, sent the way Swagger UI sends them, really bind.
    [Test]
    public async Task EnumQueryParameters_SentAsSwaggerUiSendsThem_BindToTheSelectedValues()
    {
        // Arrange
        await using var factory = new WebApplicationFactory<Program>();
        using var client = factory.CreateClient();

        // Act
        using var body = JsonDocument.Parse(await client.GetStringAsync(
            "/api/v1/Demo/EnumDocumentation?status=2&status=4&statuses=1&statuses=4&salesChannel=1&salesChannels=1&salesChannels=3"));

        // Assert
        var values = body.RootElement;
        values.GetProperty("status").GetInt32().Should().Be(6);
        values.GetProperty("statuses").EnumerateArray().Select(value => value.GetInt32()).Should().Equal(1, 4);
        values.GetProperty("salesChannel").GetInt32().Should().Be(1);
        values.GetProperty("salesChannels").EnumerateArray().Select(value => value.GetInt32()).Should().Equal(1, 3);
    }
}

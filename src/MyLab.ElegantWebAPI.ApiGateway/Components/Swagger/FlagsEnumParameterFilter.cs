using Microsoft.OpenApi;
using Swashbuckle.AspNetCore.SwaggerGen;

namespace MyLab.ElegantWebAPI.ApiGateway.Components.Swagger;

/// <summary>
/// Shows a flags enum query parameter as a multi-select list in Swagger UI.
/// The selected members are sent as repeated values, such as <c>status=2&amp;status=4</c>,
/// which ASP.NET Core binds to their bitwise OR, such as <c>6</c>.
/// </summary>
public sealed class FlagsEnumParameterFilter : IParameterFilter
{
    /// <inheritdoc/>
    public void Apply(IOpenApiParameter parameter, ParameterFilterContext context)
    {
        // IOpenApiParameter is read-only.
        var isFlagsEnum = context.ApiParameterDescription.Type?.IsDefined(typeof(FlagsAttribute), false) == true;
        if (!isFlagsEnum || parameter is not OpenApiParameter { In: ParameterLocation.Query } queryParameter)
        {
            return;
        }

        // Swagger UI renders an array of enum values as a multi-select list.
        queryParameter.Schema = new OpenApiSchema
        {
            Type = JsonSchemaType.Array,
            Items = queryParameter.Schema,
        };
    }
}

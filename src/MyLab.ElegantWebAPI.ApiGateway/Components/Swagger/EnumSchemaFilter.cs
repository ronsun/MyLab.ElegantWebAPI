using Microsoft.OpenApi;
using Swashbuckle.AspNetCore.SwaggerGen;
using System.Reflection;
using System.Xml.XPath;

namespace MyLab.ElegantWebAPI.ApiGateway.Components.Swagger;

/// <summary>
/// Lists every enum member as value, name and XML summary in the enum schema description,
/// because Swashbuckle documents an enum only as its values, such as [1, 2, 4].
/// </summary>
public sealed class EnumSchemaFilter : ISchemaFilter
{
    private readonly XPathDocument _xmlComments;

    /// <summary>
    /// Initializes a new instance of the <see cref="EnumSchemaFilter"/> class.
    /// </summary>
    /// <param name="xmlCommentsPath">The path of the XML documentation file that contains the enum member summaries.</param>
    public EnumSchemaFilter(string xmlCommentsPath)
    {
        _xmlComments = new XPathDocument(xmlCommentsPath);
    }

    /// <inheritdoc/>
    public void Apply(IOpenApiSchema schema, SchemaFilterContext context)
    {
        // IOpenApiSchema is read-only.
        // Swashbuckle passes the concrete OpenApiSchema for generated schemas.
        if (!context.Type.IsEnum || schema is not OpenApiSchema enumSchema)
        {
            return;
        }

        // Enum members are the public static fields.
        var enumMembers = context.Type.GetFields(BindingFlags.Public | BindingFlags.Static);
        var memberLines = enumMembers
            .Select(member =>
            {
                var memberName = XmlCommentsNodeNameHelper.GetMemberNameForFieldOrProperty(member);
                var summary = _xmlComments.CreateNavigator()
                    .SelectSingleNode($"/doc/members/member[@name='{memberName}']/summary")
                    ?.InnerXml;

                // Indent every summary line, the first one here and the rest through Humanize, so a multi-line summary stays inside its Markdown list item.
                return $"""
                - `{member.GetRawConstantValue()}` = {member.Name}  
                  {XmlCommentsTextHelper.Humanize(summary ?? "", $"{Environment.NewLine}  ")}

                """;
            });
        enumSchema.Description = $"""
            {enumSchema.Description}
            {string.Join(Environment.NewLine, memberLines)}
            """;
    }
}

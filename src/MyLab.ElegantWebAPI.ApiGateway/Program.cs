using Microsoft.AspNetCore.Mvc;
using MoreNet.Foundation.Conventions;
using MyLab.ElegantWebAPI.ApiGateway.Components.Swagger;
using MyLab.ElegantWebAPI.ApiGateway.Constants;
using MyLab.ElegantWebAPI.ApiGateway.Middlewares;
using NLog.Web;

namespace MyLab.ElegantWebAPI.ApiGateway;

/// <summary>
/// Entry point of the API gateway.
/// </summary>
public class Program
{
    /// <summary>
    /// Configures and runs the web application.
    /// </summary>
    public static void Main(string[] args)
    {
        var builder = WebApplication.CreateBuilder(args);

        // Replace the default providers so every ILogger<T> is written by NLog (configured in nlog.config).
        builder.Logging.ClearProviders();
        builder.Host.UseNLog();

        builder.Services.AddControllers().ConfigureApiBehaviorOptions(options =>
        {
            // Use the same ApiResponse envelope as the exception middleware instead of the default ValidationProblemDetails.
            options.InvalidModelStateResponseFactory = context =>
            {
                var errors = new ValidationProblemDetails(context.ModelState).Errors;
                return new BadRequestObjectResult(new ApiResponse<IDictionary<string, string[]>>(ApiResponseStatus.InvalidModel, errors));
            };
        });
        builder.Services.AddSwaggerGen(options =>
        {
            var xmlCommentsPath = Path.Combine(AppContext.BaseDirectory, $"{typeof(Program).Assembly.GetName().Name}.xml");
            options.IncludeXmlComments(xmlCommentsPath);

            // Registered after IncludeXmlComments so the enum summary is already set when the member list is appended.
            options.SchemaFilter<EnumSchemaFilter>(xmlCommentsPath);

            options.ParameterFilter<FlagsEnumParameterFilter>();
        });

        var app = builder.Build();

        app.UseMiddleware<GlobalExceptionHandlingMiddleware>();

        if (app.Environment.IsDevelopment())
        {
            app.UseSwagger();
            app.UseSwaggerUI(options =>
            {
                options.SwaggerEndpoint("/swagger/v1/swagger.json", app.Environment.ApplicationName);
            });
        }

        app.MapControllers();

        app.Run();
    }
}

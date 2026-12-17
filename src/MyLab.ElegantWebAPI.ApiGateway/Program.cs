using MyLab.ElegantWebAPI.ApiGateway.Middlewares;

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

        builder.Services.AddControllers();

        var app = builder.Build();

        app.UseMiddleware<GlobalExceptionHandlingMiddleware>();

        app.MapControllers();

        app.Run();
    }
}

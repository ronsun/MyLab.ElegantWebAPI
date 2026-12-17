using Microsoft.AspNetCore.Mvc;

namespace MyLab.ElegantWebAPI.ApiGateway.Controllers;

/// <summary>
/// Demo endpoints for global exception handling.
/// </summary>
[ApiController]
[Route("api/v1/[controller]/[action]")]
public sealed class DemoController : ControllerBase
{
    /// <summary>
    /// Optionally throws an unhandled exception to demonstrate the global exception handling middleware.
    /// </summary>
    /// <param name="throwException">Whether to throw an unhandled exception.</param>
    /// <returns>200 with a message when no exception is thrown.</returns>
    [HttpGet]
    public IActionResult GlobalException(bool throwException)
    {
        if (throwException)
        {
            throw new InvalidOperationException("This is a demo unhandled exception thrown from an action.");
        }

        return Ok("Everything is fine.");
    }
}

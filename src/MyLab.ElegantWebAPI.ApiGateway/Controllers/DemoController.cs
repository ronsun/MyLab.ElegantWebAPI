using Microsoft.AspNetCore.Mvc;
using MyLab.ElegantWebAPI.ApiGateway.Models.Demo;
using System.ComponentModel.DataAnnotations;

namespace MyLab.ElegantWebAPI.ApiGateway.Controllers;

/// <summary>
/// Demo endpoints for global exception handling, API versioning, model validation and enum documentation.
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

    /// <summary>
    /// Version 1 of the versioning demo, served at <c>api/v1/Demo/Versioning</c>.
    /// </summary>
    /// <returns>200 with the current version message.</returns>
    [HttpGet]
    public IActionResult Versioning()
    {
        return Ok("This is current version.");
    }

    /// <summary>
    /// Version 2 of the versioning demo, served at <c>api/v2/Demo/Versioning</c>.
    /// </summary>
    /// <returns>200 with the next version message.</returns>
    [HttpGet($"~/api/v2/[controller]/{nameof(Versioning)}")]
    public IActionResult VersioningV2()
    {
        return Ok("This is next version.");
    }

    /// <summary>
    /// Model validation demo.
    /// </summary>
    /// <param name="request">The request to validate.</param>
    /// <returns>200 when the request is valid.</returns>
    [HttpPost]
    public IActionResult AdvancedModelValidation(ValidatableModel request)
    {
        return Ok();
    }

    /// <summary>
    /// Enum documentation demo, with one parameter for each way an enum is sent.
    /// See each enum's schema in Swagger for its members' values, names and summaries.
    /// </summary>
    /// <param name="status">A flags enum as one value: several statuses are picked and sent as <c>status=2&amp;status=4</c>, bound to their bitwise OR.</param>
    /// <param name="statuses">A flags enum as a collection: each picked status is sent as its own value.</param>
    /// <param name="salesChannel">A non-flags enum as one value: exactly one channel is picked.</param>
    /// <param name="salesChannels">A non-flags enum as a collection: each picked channel is sent as its own value.</param>
    /// <returns>200 with the received values.</returns>
    [HttpGet]
    public IActionResult EnumDocumentation(
        [EnumDataType(typeof(OrderStatus))] OrderStatus status,
        [FromQuery] OrderStatus[] statuses,
        SalesChannel? salesChannel,
        [FromQuery] SalesChannel[] salesChannels)
    {
        return Ok(new { status, statuses, salesChannel, salesChannels });
    }
}

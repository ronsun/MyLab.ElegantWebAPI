# MyLab.ElegantWebAPI

A minimal ASP.NET Core Web API demo that collects best practices. Each topic keeps only its core concept.

## How to run

```shell
dotnet run --project src/MyLab.ElegantWebAPI.ApiGateway
dotnet test
```

Swagger UI (Development only): http://localhost:5193/swagger

## Design notes

### 1. Global exception handling

- Unhandled exceptions are intercepted in one place (`GlobalExceptionHandlingMiddleware`), so there is no need to repeat `try/catch` everywhere.
- Action/exception filters and middleware run at different stages of a request. Filters only cover the MVC part (actions, model binding, other filters), while the middleware covers everything registered after it, including other middleware. That is why it is registered first among the app's middleware in `Program.cs`.
- The client receives a 500 with the common `ApiResponse` envelope (`"status": "UnexpectedException"`) instead of the exception details, so internals are not leaked.

### 2. Swagger

- Convenient for trying out the API during development; it replaces the `.http` file for manual testing, and F5 opens it directly.
- Enabled only in the Development environment, so it cannot be used to discover the API surface in production.
- XML comments are the API documentation: `GenerateDocumentationFile` in the csproj makes the compiler write `<assembly>.xml`, and `IncludeXmlComments` in `AddSwaggerGen` loads it.
- So `<summary>`, `<param>` and `<returns>` on actions, and `<summary>` on model properties, appear in Swagger UI; just write normal XML doc comments, no extra attributes.
- Warning CS1591 (missing XML comment) keeps every public member documented.

#### Enum documentation

- Swashbuckle documents an enum only as its values, such as `[1, 2, 4]`, so readers cannot tell what each value means.
- The built-in alternative, `JsonStringEnumConverter`, changes the API contract from integers to strings and still shows no comments.
- So `Components/Swagger/EnumSchemaFilter` keeps the integers and lists each member's value, name and XML `<summary>` in the enum schema description. A summary can use Markdown, code blocks, `<see cref>` and `<see href>` (see `OrderStatus`):

```text
Lifecycle status of an order, sent as an integer.
- `1` = Pending
  Placed and waiting for payment.
- `2` = Paid
  The payment is confirmed and the order is being packed.
- `4` = Shipped
  Handed over to the carrier. This is the final status.
```

- By convention every enum is `[Flags]` with power-of-two values starting at `1` (no zero member), so conditions can combine members with bitwise OR regardless of their meaning, such as `(status & (OrderStatus.Paid | OrderStatus.Shipped)) != 0`. `SalesChannel` is the only non-flags exception, kept to show how a non-flags enum is listed and picked; its values still start at `1`, so `0` never has a meaning.
- The wire format stays an integer, and a combination is the sum: `6` = Paid | Shipped. The description lists only single members, which is enough as documentation.

#### Enum parameters

- Swagger UI shows an enum query parameter as a single-select list, so a flags combination such as `Paid | Shipped` (`6`) cannot be picked at all.
- `Components/Swagger/FlagsEnumParameterFilter` turns a `[Flags]` enum parameter into a multi-select list. The picked members are sent as `status=2&status=4`, which the default model binding already combines into `6`, so the API itself does not change.
- Collections such as `OrderStatus[]` and `SalesChannel[]` are already multi-select lists, sent as repeated values. A non-flags enum stays a single-select list, and a nullable one such as `SalesChannel?` binds to `null` when nothing is picked.
- `Demo/EnumDocumentation` shows all four cases.

### 3. Logger

- NLog replaces the default logging providers, so every `ILogger<T>` writes through NLog (configured in `nlog.config`).
- Logs go to the console and to one file per day (`logs/yyyy-MM-dd.log` next to the app binaries), with exception details included.
- Each line contains the request's `traceId`, which matches the `traceId` in the ProblemDetails response, so an error reported by a client can be found in the log.

### 4. API versioning

- No package: the version is simply part of the route, which keeps the code cleaner.
- Multiple versions run side by side while staying easy to maintain: the controller route carries the current version, and a new version of an action sits next to the old one with its own route.
- The new version's action method name is "dirty" (e.g. `VersioningV2`), but its route uses the correct clean name, so retiring the old version is easy and causes no breaking changes for clients of the new version.

```csharp
[Route("api/v1/[controller]/[action]")]
public sealed class DemoController : ControllerBase
{
    [HttpGet]
    public IActionResult Versioning() // GET api/v1/Demo/Versioning
    {
        // ...
    }

    [HttpGet($"~/api/v2/[controller]/{nameof(Versioning)}")]
    public IActionResult VersioningV2() // GET api/v2/Demo/Versioning
    {
        // ...
    }
}
```

- Add a new version: add an action named `XxxV2` next to `Xxx`, with `[HttpGet($"~/api/v2/[controller]/{nameof(Xxx)}")]`.
- Retire the old version: delete `Xxx` and rename `XxxV2` to `Xxx`. The route still resolves to `api/v2/[controller]/Xxx`, so v2 clients see no change; only the v1 URL goes away.

### 5. Model validation

- Single-field rules are attributes, including built-in `[Range]`, and custom `[Digits]` from MoreNet.Foundation 1.3.0+).
- Cross-field rules go in `IValidatableObject.Validate`.
- Only `[Required]` rejects a missing value; other attributes skip null. So value-type fields are nullable (`int?`), and an optional field simply has no `[Required]`.
- With `[ApiController]`, an invalid request gets a 400 before the action runs, in the same `ApiResponse` envelope as the exception middleware (`InvalidModelStateResponseFactory` in `Program.cs`):

```json
{
  "status": "InvalidModel",
  "data": {
    "Quantity": ["The field Quantity must be between 1 and 100."]
  }
}
```

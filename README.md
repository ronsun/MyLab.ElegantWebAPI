# MyLab.ElegantWebAPI

A minimal ASP.NET Core Web API demo that collects best practices. Each topic keeps only its core concept.

## How to run

```shell
dotnet run --project src/MyLab.ElegantWebAPI.ApiGateway
dotnet test
```

## Design notes

### 1. Global exception handling

- Unhandled exceptions are intercepted in one place (`GlobalExceptionHandlingMiddleware`), so there is no need to repeat `try/catch` everywhere.
- Action/exception filters and middleware run at different stages of a request. Filters only cover the MVC part (actions, model binding, other filters), while the middleware covers everything registered after it, including other middleware. That is why it is registered first among the app's middleware in `Program.cs`.
- The client receives a 500 with the common `ApiResponse` envelope (`"status": "UnexpectedException"`) instead of the exception details, so internals are not leaked.

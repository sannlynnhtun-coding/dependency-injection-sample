# Dependency Injection Sample

A .NET 10 ASP.NET Core Web API that demonstrates constructor injection and how to swap service implementations through the built-in dependency injection container. The sale endpoint uses a simulated service to illustrate the request flow.

## Run the sample

From the repository root, use the .NET 10 SDK.

```sh
dotnet run --project dependency-injection-sample.csproj --launch-profile http
```

Send a request to the local API using `curl` (`curl.exe` on Windows). The JSON body uses the fields from `SalRequest`.

```sh
curl -X POST http://localhost:5289/api/sale/order -H "Content-Type: application/json" -d '{"productId":"demo-001","quantity":1}'
```

The default implementation returns HTTP 200 with a generated `orderId` and a `status` of `Success`.

## Request workflow

```mermaid
flowchart TD
    A["Program.cs registers scoped ISaleService"] --> B["Default implementation is RealSaleService"]
    C["Client sends POST /api/sale/order"] --> D["ASP.NET Core routes the request"]
    D --> E["Construct SaleController for the request"]
    B -->|Inject registered implementation| E
    E --> F["Order action receives the bound SalRequest"]
    F --> G["Call ISaleService.Order"]
    G --> H["Service returns a simulated order response"]
    H --> I["Controller returns HTTP 200 with JSON"]
```

1. [Program.cs](Program.cs) registers controllers and maps `ISaleService` to `RealSaleService` with `AddScoped`. A scoped service is resolved once per request scope.
2. ASP.NET Core routes `POST /api/sale/order` to [SaleController](Controllers/SaleController.cs) and provides its `ISaleService` through the constructor.
3. The controller passes the bound request to `ISaleService.Order`. [RealSaleService](Services/RealSaleService.cs) creates a simulated order response, and the controller returns it as JSON.
4. To try the alternate implementation, replace the active `ISaleService` registration with `builder.Services.AddScoped<ISaleService, FakeSaleService>();` and restart. Repeat the same request to see HTTP 200 with a `status` of `Failed`. The controller uses the same interface in both runs.

## Other examples

- [CoreBankingService.cs](Services/CoreBankingService.cs) contains two simulated account lookup implementations. `CoreBankingService` is registered as scoped, and the sale endpoint only uses `ISaleService`.
- [OtpService.cs](Services/OtpService.cs) contains three in-memory `IOtpService` implementations. They are standalone examples with no container registration or API route.
- [dependency-injection-sample.http](dependency-injection-sample.http) contains a request for the separate `GET /weatherforecast` endpoint.

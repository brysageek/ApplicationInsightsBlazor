# Usage Examples

This document provides comprehensive examples of using the Brysageek.ApplicationInsights.Blazor.Wasm library.

## Table of Contents
- [Basic Setup](#basic-setup)
- [Configuration from appsettings.json](#configuration-from-appsettingsjson)
- [Tracking Events](#tracking-events)
- [Exception Handling](#exception-handling)
- [Custom Metrics](#custom-metrics)
- [Page View Tracking](#page-view-tracking)
- [User Context](#user-context)
- [Dependency Tracking](#dependency-tracking)

## Basic Setup

### 1. Install the Package
```bash
dotnet add package Brysageek.ApplicationInsights.Blazor.Wasm
```

### 2. Add Application Insights JS SDK
In `wwwroot/index.html`:
```html
<script src="https://js.monitor.azure.com/scripts/b/ai.3.gbl.min.js"></script>
```

### 3. Register Service
In `Program.cs`:
```csharp
using Brysageek.ApplicationInsights.Blazor.Wasm.Extensions;

builder.Services.AddApplicationInsights();
```

### 4. Initialize
In `App.razor`:
```csharp
@using Brysageek.ApplicationInsights.Blazor.Wasm.Services
@using Brysageek.ApplicationInsights.Blazor.Wasm.Models
@inject IApplicationInsightsService AppInsights

@code {
    protected override async Task OnInitializedAsync()
    {
        await AppInsights.InitializeAsync("YOUR_CONNECTION_STRING");
    }
}
```

## Configuration from appsettings.json

### 1. Create Configuration File
`wwwroot/appsettings.json`:
```json
{
  "ApplicationInsights": {
    "ConnectionString": "InstrumentationKey=...;IngestionEndpoint=..."
  }
}
```

### 2. Load Configuration
In `Program.cs`:
```csharp
using Microsoft.Extensions.Configuration;

var builder = WebAssemblyHostBuilder.CreateDefault(args);

// Add configuration
using var http = new HttpClient { BaseAddress = new Uri(builder.HostEnvironment.BaseAddress) };
using var response = await http.GetAsync("appsettings.json");
using var stream = await response.Content.ReadAsStreamAsync();
builder.Configuration.AddJsonStream(stream);

builder.Services.AddApplicationInsights();
```

In `App.razor`:
```csharp
@inject IConfiguration Configuration
@inject IApplicationInsightsService AppInsights

@code {
    protected override async Task OnInitializedAsync()
    {
        var connectionString = Configuration["ApplicationInsights:ConnectionString"];
        await AppInsights.InitializeAsync(connectionString);
    }
}
```

## Tracking Events

### Simple Event
```csharp
await AppInsights.TrackEventAsync("UserLogin");
```

### Event with Properties
```csharp
await AppInsights.TrackEventAsync("ButtonClicked", new Dictionary<string, string>
{
    ["ButtonId"] = "submit-form",
    ["Page"] = "ContactUs",
    ["UserRole"] = "Admin"
});
```

### Event with Measurements
```csharp
await AppInsights.TrackEventAsync("FormSubmitted", 
    properties: new Dictionary<string, string>
    {
        ["FormType"] = "ContactUs"
    },
    measurements: new Dictionary<string, double>
    {
        ["FieldsCompleted"] = 5,
        ["TimeTakenSeconds"] = 45.2
    });
```

## Exception Handling

### Basic Exception Tracking
```csharp
try
{
    await ProcessData();
}
catch (Exception ex)
{
    await AppInsights.TrackExceptionAsync(ex);
}
```

### Exception with Context
```csharp
try
{
    var result = await apiClient.GetDataAsync();
}
catch (HttpRequestException ex)
{
    await AppInsights.TrackExceptionAsync(ex, SeverityLevel.Error, 
        new Dictionary<string, string>
        {
            ["Endpoint"] = "/api/data",
            ["Method"] = "GET",
            ["UserId"] = currentUserId
        });
}
```

### Global Exception Handler
Create a component `GlobalExceptionHandler.razor`:
```csharp
@inject IApplicationInsightsService AppInsights
@inherits ComponentBase

@code {
    protected override void OnInitialized()
    {
        AppDomain.CurrentDomain.UnhandledException += async (sender, args) =>
        {
            var exception = (Exception)args.ExceptionObject;
            await AppInsights.TrackExceptionAsync(exception, SeverityLevel.Critical);
        };
    }
}
```

## Custom Metrics

### Simple Metric
```csharp
await AppInsights.TrackMetricAsync("PageLoadTime", 523.5);
```

### Metric with Statistical Data
```csharp
await AppInsights.TrackMetricAsync(
    name: "ApiResponseTime",
    average: 125.5,
    sampleCount: 100,
    min: 50.0,
    max: 300.0,
    properties: new Dictionary<string, string>
    {
        ["Endpoint"] = "/api/users"
    });
```

### Tracking Custom Business Metrics
```csharp
private async Task TrackOrderMetrics(Order order)
{
    await AppInsights.TrackMetricAsync("OrderValue", order.TotalAmount, 
        properties: new Dictionary<string, string>
        {
            ["Currency"] = order.Currency,
            ["CustomerType"] = order.CustomerType
        });
        
    await AppInsights.TrackEventAsync("OrderCompleted", 
        new Dictionary<string, string>
        {
            ["OrderId"] = order.Id.ToString(),
            ["PaymentMethod"] = order.PaymentMethod
        },
        new Dictionary<string, double>
        {
            ["ItemCount"] = order.Items.Count,
            ["TotalAmount"] = order.TotalAmount
        });
}
```

## Page View Tracking

### Automatic Page View Tracking
In `App.razor`:
```csharp
@inject NavigationManager Navigation
@inject IApplicationInsightsService AppInsights
@implements IDisposable

@code {
    protected override void OnInitialized()
    {
        Navigation.LocationChanged += OnLocationChanged;
    }

    private async void OnLocationChanged(object? sender, LocationChangedEventArgs e)
    {
        await AppInsights.TrackPageViewAsync(
            name: GetPageName(e.Location),
            uri: e.Location
        );
    }

    private string GetPageName(string url)
    {
        var uri = new Uri(url);
        return uri.AbsolutePath switch
        {
            "/" => "Home",
            "/counter" => "Counter",
            "/weather" => "Weather",
            _ => uri.AbsolutePath
        };
    }

    public void Dispose()
    {
        Navigation.LocationChanged -= OnLocationChanged;
    }
}
```

### Manual Page View
```csharp
await AppInsights.TrackPageViewAsync(
    name: "ProductDetails",
    uri: $"/products/{productId}",
    properties: new Dictionary<string, string>
    {
        ["ProductId"] = productId.ToString(),
        ["Category"] = product.Category
    }
);
```

### Timed Page View
```csharp
protected override async Task OnInitializedAsync()
{
    await AppInsights.StartTrackPageAsync("Dashboard");
}

protected override async Task OnAfterRenderAsync(bool firstRender)
{
    if (firstRender)
    {
        await AppInsights.StopTrackPageAsync("Dashboard", "/dashboard", 
            new Dictionary<string, string>
            {
                ["DataLoaded"] = "true"
            });
    }
}
```

## User Context

### Set Authenticated User
After successful login:
```csharp
private async Task OnLoginSuccess(string userId, string accountId)
{
    await AppInsights.SetAuthenticatedUserContextAsync(userId, accountId);
    
    await AppInsights.TrackEventAsync("UserLoggedIn", 
        new Dictionary<string, string>
        {
            ["LoginMethod"] = "OAuth",
            ["AccountType"] = "Premium"
        });
}
```

### Clear User Context
On logout:
```csharp
private async Task OnLogout()
{
    await AppInsights.TrackEventAsync("UserLoggedOut");
    await AppInsights.ClearAuthenticatedUserContextAsync();
}
```

## Dependency Tracking

### HTTP Dependency
```csharp
private async Task<T> TrackHttpCall<T>(Func<Task<T>> httpCall, string endpoint)
{
    var id = Guid.NewGuid().ToString();
    var startTime = DateTime.UtcNow;
    
    try
    {
        var result = await httpCall();
        var duration = (DateTime.UtcNow - startTime).TotalMilliseconds;
        
        await AppInsights.TrackDependencyAsync(
            id: id,
            name: $"GET {endpoint}",
            duration: duration,
            success: true,
            resultCode: 200,
            type: "HTTP",
            data: endpoint,
            target: new Uri(endpoint).Host
        );
        
        return result;
    }
    catch (Exception ex)
    {
        var duration = (DateTime.UtcNow - startTime).TotalMilliseconds;
        
        await AppInsights.TrackDependencyAsync(
            id: id,
            name: $"GET {endpoint}",
            duration: duration,
            success: false,
            resultCode: 500,
            type: "HTTP",
            data: endpoint,
            target: new Uri(endpoint).Host
        );
        
        throw;
    }
}

// Usage
var data = await TrackHttpCall(() => httpClient.GetFromJsonAsync<Data>("/api/data"), "/api/data");
```

### Database Dependency
```csharp
private async Task TrackDatabaseCall(Func<Task> databaseOperation, string query)
{
    var id = Guid.NewGuid().ToString();
    var startTime = DateTime.UtcNow;
    
    try
    {
        await databaseOperation();
        var duration = (DateTime.UtcNow - startTime).TotalMilliseconds;
        
        await AppInsights.TrackDependencyAsync(
            id: id,
            name: "SQL Query",
            duration: duration,
            success: true,
            resultCode: 0,
            type: "SQL",
            data: query,
            target: "database-server"
        );
    }
    catch (Exception ex)
    {
        var duration = (DateTime.UtcNow - startTime).TotalMilliseconds;
        
        await AppInsights.TrackDependencyAsync(
            id: id,
            name: "SQL Query",
            duration: duration,
            success: false,
            resultCode: -1,
            type: "SQL",
            data: query,
            target: "database-server"
        );
        
        throw;
    }
}
```

## Advanced Configuration

### Full Configuration Example
```csharp
var config = new ApplicationInsightsConfig
{
    ConnectionString = "YOUR_CONNECTION_STRING",
    EnableAutoRouteTracking = true,
    EnableRequestHeaderTracking = true,
    EnableResponseHeaderTracking = true,
    EnableDebug = false, // Set to true for development
    MaxBatchSizeInBytes = 10000,
    MaxBatchInterval = 15000,
    DisableExceptionTracking = false,
    DisableTelemetry = false,
    EnableCorsCorrelation = true,
    DisableFetchTracking = false,
    DisableAjaxTracking = false,
    EnableUnhandledPromiseRejectionTracking = true
};

await AppInsights.InitializeAsync(config.ConnectionString, config);
```

## Best Practices

1. **Initialize Early**: Initialize Application Insights in `App.razor` or main layout
2. **Use Meaningful Names**: Use descriptive event and metric names
3. **Add Context**: Always include relevant properties with telemetry
4. **Handle Errors**: Wrap tracking calls in try-catch to prevent telemetry failures from breaking your app
5. **Performance**: Use `FlushAsync()` sparingly as it forces immediate transmission
6. **Privacy**: Be mindful of PII in custom properties
7. **Testing**: Use debug mode during development, disable in production

## Flushing Telemetry

Force send all pending telemetry (use sparingly):
```csharp
await AppInsights.FlushAsync();
```

Typical use case - before navigation away:
```csharp
private async Task OnNavigatingAway()
{
    await AppInsights.TrackEventAsync("LeavingPage");
    await AppInsights.FlushAsync();
}
```

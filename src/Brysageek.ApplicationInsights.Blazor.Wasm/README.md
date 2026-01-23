# Brysageek.ApplicationInsights.Blazor.Wasm

A Blazor WebAssembly library for integrating Azure Application Insights telemetry using the Application Insights JavaScript SDK.

**Created by Brysageek**

## Features

- 🚀 Easy integration with Blazor WebAssembly applications
- 📊 Full Application Insights JS SDK functionality
- 🔄 Automatic page view tracking
- 📝 Event, exception, trace, and metric tracking
- 🎯 Custom telemetry support
- 🔐 Authenticated user context management
- ⚡ Built on the official Application Insights JavaScript SDK

## Installation

### 1. Install the NuGet Package

```bash
dotnet add package Brysageek.ApplicationInsights.Blazor.Wasm
```

### 2. Add Application Insights JS SDK to your index.html

In your `wwwroot/index.html`, add the Application Insights JavaScript SDK before the closing `</head>` tag:

```html
<script src="https://js.monitor.azure.com/scripts/b/ai.3.gbl.min.js"></script>
```

Or use a specific version:

```html
<script src="https://js.monitor.azure.com/scripts/b/ai.3.1.2.gbl.min.js"></script>
```

### 3. Register the Service

In your `Program.cs`, add the Application Insights service:

```csharp
using Brysageek.ApplicationInsights.Blazor.Wasm.Extensions;

var builder = WebAssemblyHostBuilder.CreateDefault(args);
// ... other configurations

builder.Services.AddApplicationInsights();

await builder.Build().RunAsync();
```

### 4. Initialize Application Insights

Initialize Application Insights in your `App.razor` or main component:

```csharp
@inject IApplicationInsightsService AppInsights

@code {
    protected override async Task OnInitializedAsync()
    {
        await AppInsights.InitializeAsync("YOUR_CONNECTION_STRING");
    }
}
```

Or with custom configuration:

```csharp
@code {
    protected override async Task OnInitializedAsync()
    {
        var config = new ApplicationInsightsConfig
        {
            EnableAutoRouteTracking = true,
            EnableDebug = true,
            MaxBatchInterval = 10000
        };
        
        await AppInsights.InitializeAsync("YOUR_CONNECTION_STRING", config);
    }
}
```

## Usage

### Inject the Service

```csharp
@inject IApplicationInsightsService AppInsights
```

### Track Events

```csharp
await AppInsights.TrackEventAsync("ButtonClicked", new Dictionary<string, string>
{
    ["ButtonName"] = "SubmitButton",
    ["Page"] = "ContactForm"
});
```

### Track Page Views

```csharp
await AppInsights.TrackPageViewAsync("Home", "/", new Dictionary<string, string>
{
    ["CustomProperty"] = "Value"
});
```

### Track Exceptions

```csharp
try
{
    // Your code
}
catch (Exception ex)
{
    await AppInsights.TrackExceptionAsync(ex, SeverityLevel.Error, new Dictionary<string, string>
    {
        ["ErrorLocation"] = "DataProcessing"
    });
}
```

### Track Traces

```csharp
await AppInsights.TrackTraceAsync("User logged in successfully", SeverityLevel.Information, new Dictionary<string, string>
{
    ["UserId"] = userId
});
```

### Track Metrics

```csharp
await AppInsights.TrackMetricAsync("ResponseTime", 125.5, properties: new Dictionary<string, string>
{
    ["Endpoint"] = "/api/users"
});
```

### Track Dependencies

```csharp
await AppInsights.TrackDependencyAsync(
    id: Guid.NewGuid().ToString(),
    name: "GET /api/users",
    duration: 150.0,
    success: true,
    resultCode: 200,
    type: "HTTP",
    data: "https://api.example.com/users",
    target: "api.example.com"
);
```

### Set Authenticated User Context

```csharp
await AppInsights.SetAuthenticatedUserContextAsync("user123", "account456");
```

### Clear User Context

```csharp
await AppInsights.ClearAuthenticatedUserContextAsync();
```

### Start/Stop Page Tracking

```csharp
// Start tracking
await AppInsights.StartTrackPageAsync("LongRunningPage");

// ... user interactions ...

// Stop tracking
await AppInsights.StopTrackPageAsync("LongRunningPage", "/long-running");
```

### Flush Telemetry

```csharp
await AppInsights.FlushAsync();
```

## Configuration Options

The `ApplicationInsightsConfig` class supports the following options:

| Property | Type | Default | Description |
|----------|------|---------|-------------|
| `ConnectionString` | `string?` | `null` | Application Insights connection string |
| `EnableAutoRouteTracking` | `bool` | `true` | Automatically track route changes |
| `EnableRequestHeaderTracking` | `bool` | `false` | Track request headers |
| `EnableResponseHeaderTracking` | `bool` | `false` | Track response headers |
| `EnableDebug` | `bool` | `false` | Enable debug mode |
| `MaxBatchSizeInBytes` | `int` | `10000` | Maximum batch size for telemetry |
| `MaxBatchInterval` | `int` | `15000` | Maximum interval between batches (ms) |
| `DisableExceptionTracking` | `bool` | `false` | Disable automatic exception tracking |
| `DisableTelemetry` | `bool` | `false` | Disable all telemetry |
| `EnableCorsCorrelation` | `bool` | `false` | Enable CORS correlation |
| `DisableFetchTracking` | `bool` | `false` | Disable fetch API tracking |
| `DisableAjaxTracking` | `bool` | `false` | Disable AJAX tracking |
| `EnableUnhandledPromiseRejectionTracking` | `bool` | `false` | Track unhandled promise rejections |

## Example: Tracking Navigation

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
            name: e.Location,
            uri: e.Location
        );
    }

    public void Dispose()
    {
        Navigation.LocationChanged -= OnLocationChanged;
    }
}
```

## Getting Your Connection String

1. Go to the [Azure Portal](https://portal.azure.com)
2. Navigate to your Application Insights resource
3. Copy the **Connection String** from the Overview page
4. Use it in the `InitializeAsync` method

## Requirements

- .NET 10.0 or later
- Blazor WebAssembly
- Application Insights JavaScript SDK (loaded via CDN)

## License

MIT

## Contributing

Contributions are welcome! Please feel free to submit a Pull Request.

## Support

For issues and questions, please use the GitHub Issues page.

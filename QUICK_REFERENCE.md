# Quick Reference - Brysageek.ApplicationInsights.Blazor.Wasm

## Installation
```bash
dotnet add package Brysageek.ApplicationInsights.Blazor.Wasm
```

## Setup (3 Steps)

### 1. Add to index.html
```html
<script src="https://js.monitor.azure.com/scripts/b/ai.3.gbl.min.js"></script>
```

### 2. Register in Program.cs
```csharp
using Brysageek.ApplicationInsights.Blazor.Wasm.Extensions;
builder.Services.AddApplicationInsights();
```

### 3. Initialize in App.razor
```csharp
@inject IApplicationInsightsService AppInsights
await AppInsights.InitializeAsync("YOUR_CONNECTION_STRING");
```

## Common Usage

### Track Event
```csharp
await AppInsights.TrackEventAsync("ButtonClicked", new Dictionary<string, string>
{
    ["ButtonId"] = "submit",
    ["Page"] = "Home"
});
```

### Track Exception
```csharp
catch (Exception ex)
{
    await AppInsights.TrackExceptionAsync(ex, SeverityLevel.Error);
}
```

### Track Page View
```csharp
await AppInsights.TrackPageViewAsync("Home", "/");
```

### Track Metric
```csharp
await AppInsights.TrackMetricAsync("LoadTime", 523.5);
```

### Set User Context
```csharp
await AppInsights.SetAuthenticatedUserContextAsync(userId, accountId);
```

## Configuration
```csharp
var config = new ApplicationInsightsConfig
{
    EnableAutoRouteTracking = true,
    EnableDebug = false,
    MaxBatchInterval = 15000
};
await AppInsights.InitializeAsync(connectionString, config);
```

## Auto Page Tracking
```csharp
@inject NavigationManager Navigation
@implements IDisposable

protected override void OnInitialized()
{
    Navigation.LocationChanged += async (s, e) =>
        await AppInsights.TrackPageViewAsync(e.Location, e.Location);
}

public void Dispose()
{
    Navigation.LocationChanged -= OnLocationChanged;
}
```

## Files to Review
- **README.md** - Main documentation
- **USAGE.md** - Detailed examples
- **samples/SampleApp** - Working demo
- **PROJECT_SUMMARY.md** - Complete overview

## Get Connection String
1. Azure Portal → Application Insights
2. Copy "Connection String" from Overview
3. Format: `InstrumentationKey=...;IngestionEndpoint=...`

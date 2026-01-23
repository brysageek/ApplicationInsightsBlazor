# Brysageek Application Insights Blazor WASM

[![Build](https://github.com/Brysageek/ApplicationInsightsBlazor/actions/workflows/build.yml/badge.svg)](https://github.com/Brysageek/ApplicationInsightsBlazor/actions/workflows/build.yml)
[![NuGet](https://img.shields.io/nuget/v/Brysageek.ApplicationInsights.Blazor.Wasm.svg)](https://www.nuget.org/packages/Brysageek.ApplicationInsights.Blazor.Wasm/)
[![License: MIT](https://img.shields.io/badge/License-MIT-yellow.svg)](https://opensource.org/licenses/MIT)

A comprehensive Blazor WebAssembly library that integrates Azure Application Insights telemetry using the Application Insights JavaScript SDK.

**Created by Brysageek**

## 📦 Project Structure

```
ApplicationInsightsBlazor/
├── src/
│   └── Brysageek.ApplicationInsights.Blazor.Wasm/     # Main library project
│       ├── Extensions/                  # Service registration extensions
│       ├── Models/                      # Configuration and enum models
│       ├── Services/                    # Application Insights service
│       └── wwwroot/                     # JavaScript interop files
└── samples/
    └── SampleApp/                       # Example Blazor WASM app
```

## 🚀 Quick Start

### Installation

```bash
dotnet add package Brysageek.ApplicationInsights.Blazor.Wasm
```

### Setup

1. **Add the Application Insights JS SDK to your `index.html`:**

```html
<script src="https://js.monitor.azure.com/scripts/b/ai.3.gbl.min.js"></script>
```

2. **Register the service in `Program.cs`:**

```csharp
using Brysageek.ApplicationInsights.Blazor.Wasm.Extensions;

builder.Services.AddApplicationInsights();
```

3. **Initialize in your `App.razor`:**

```csharp
@inject IApplicationInsightsService AppInsights

@code {
    protected override async Task OnInitializedAsync()
    {
        await AppInsights.InitializeAsync("YOUR_CONNECTION_STRING");
    }
}
```

## 📚 Features

- ✅ **Event Tracking** - Track custom events with properties and measurements
- ✅ **Page View Tracking** - Automatic and manual page view tracking
- ✅ **Exception Tracking** - Capture and log exceptions with context
- ✅ **Trace Logging** - Log diagnostic messages with severity levels
- ✅ **Metric Tracking** - Track custom metrics and KPIs
- ✅ **Dependency Tracking** - Monitor external service calls
- ✅ **User Context** - Set authenticated user information
- ✅ **Custom Configuration** - Fine-tune telemetry behavior

## 📖 Documentation

- [Library README](src/Brysageek.ApplicationInsights.Blazor.Wasm/README.md) - Detailed API reference
- [Usage Guide](USAGE.md) - Comprehensive examples
- [Quick Reference](QUICK_REFERENCE.md) - Quick start guide
- [CI/CD Guide](CI_CD_GUIDE.md) - Automated publishing setup
- [Publishing Guide](PUBLISHING_GUIDE.md) - Manual NuGet publishing

## 🔄 CI/CD & Automated Publishing

This project uses GitHub Actions for automated building and publishing:

- **Automatic builds** on every push to main/develop
- **Pre-release publishing** when pushing to develop branch (e.g., 1.0.0-beta.1)
- **Stable release publishing** when creating a GitHub Release
- **Manual workflow triggers** for custom versions

See [CI/CD Guide](CI_CD_GUIDE.md) for setup instructions and usage.

## 🎯 Sample Application

The `samples/SampleApp` project demonstrates:

- Service registration and initialization
- Automatic page view tracking on navigation
- Event tracking on button clicks
- Metric tracking
- Exception tracking and handling

### Running the Sample

```bash
cd samples/SampleApp
dotnet run
```

**Note:** Replace the connection string in `App.razor` with your actual Application Insights connection string.

## 🔧 Building the Library

```bash
# Build the solution
dotnet build

# Pack the NuGet package
dotnet pack src/Brysageek.ApplicationInsights.Blazor.Wasm/Brysageek.ApplicationInsights.Blazor.Wasm.csproj -c Release
```

The NuGet package will be generated in `src/Brysageek.ApplicationInsights.Blazor.Wasm/bin/Release/`.

## 📋 Requirements

- .NET 10.0 or later
- Blazor WebAssembly
- Application Insights JavaScript SDK (loaded via CDN)

## 🤝 Contributing

Contributions are welcome! Please feel free to submit issues and pull requests.

## 📄 License

This project is licensed under the MIT License.

## 🔗 Resources

- [Azure Application Insights Documentation](https://docs.microsoft.com/azure/azure-monitor/app/app-insights-overview)
- [Application Insights JavaScript SDK](https://github.com/microsoft/ApplicationInsights-JS)
- [Blazor Documentation](https://docs.microsoft.com/aspnet/core/blazor/)

## 💡 Getting Your Connection String

1. Create an Application Insights resource in the [Azure Portal](https://portal.azure.com)
2. Navigate to your Application Insights resource
3. Find the **Connection String** on the Overview page
4. Use it to initialize the service in your Blazor app

## ⚠️ Important Notes

- The Application Insights JavaScript SDK must be loaded before your Blazor app initializes
- Connection strings should be stored securely (e.g., in configuration, not hardcoded)
- Consider disabling debug mode in production environments
- Telemetry data may take a few minutes to appear in the Azure Portal

## 📊 Telemetry Examples

### Track an Event
```csharp
await AppInsights.TrackEventAsync("UserAction", new Dictionary<string, string>
{
    ["Action"] = "ButtonClick",
    ["Page"] = "Home"
});
```

### Track an Exception
```csharp
try
{
    // Your code
}
catch (Exception ex)
{
    await AppInsights.TrackExceptionAsync(ex, SeverityLevel.Error);
}
```

### Track a Metric
```csharp
await AppInsights.TrackMetricAsync("ProcessingTime", 125.5);
```

## 🎓 Support

For issues and questions:
- Open an issue on GitHub
- Check the [documentation](src/Brysageek.ApplicationInsights.Blazor.Wasm/README.md)
- Review the [sample application](samples/SampleApp)

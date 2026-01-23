using Brysageek.ApplicationInsights.Blazor.Wasm.Models;
using Microsoft.JSInterop;

namespace Brysageek.ApplicationInsights.Blazor.Wasm.Services;

public interface IApplicationInsightsService
{
    Task InitializeAsync(string connectionString, ApplicationInsightsConfig? config = null);
    Task TrackEventAsync(string name, Dictionary<string, string>? properties = null, Dictionary<string, double>? measurements = null);
    Task TrackPageViewAsync(string? name = null, string? uri = null, Dictionary<string, string>? properties = null, Dictionary<string, double>? measurements = null);
    Task TrackExceptionAsync(Exception exception, SeverityLevel severityLevel = SeverityLevel.Error, Dictionary<string, string>? properties = null, Dictionary<string, double>? measurements = null);
    Task TrackTraceAsync(string message, SeverityLevel severityLevel = SeverityLevel.Information, Dictionary<string, string>? properties = null);
    Task TrackMetricAsync(string name, double average, int? sampleCount = null, double? min = null, double? max = null, Dictionary<string, string>? properties = null);
    Task TrackDependencyAsync(string id, string name, double duration, bool success, int resultCode, string? type = null, string? data = null, string? target = null, Dictionary<string, string>? properties = null, Dictionary<string, double>? measurements = null);
    Task SetAuthenticatedUserContextAsync(string authenticatedUserId, string? accountId = null, bool storeInCookie = false);
    Task ClearAuthenticatedUserContextAsync();
    Task StartTrackPageAsync(string name);
    Task StopTrackPageAsync(string name, string? url = null, Dictionary<string, string>? properties = null, Dictionary<string, double>? measurements = null);
    Task FlushAsync();
}

public class ApplicationInsightsService : IApplicationInsightsService, IAsyncDisposable
{
    private readonly Lazy<Task<IJSObjectReference>> _moduleTask;
    private bool _initialized = false;

    public ApplicationInsightsService(IJSRuntime jsRuntime)
    {
        _moduleTask = new Lazy<Task<IJSObjectReference>>(() => jsRuntime.InvokeAsync<IJSObjectReference>(
            "import", "./_content/Brysageek.ApplicationInsights.Blazor.Wasm/applicationInsights.js").AsTask());
    }

    public async Task InitializeAsync(string connectionString, ApplicationInsightsConfig? config = null)
    {
        if (_initialized)
            return;

        var module = await _moduleTask.Value;
        var configDict = config != null ? new Dictionary<string, object>
        {
            ["enableAutoRouteTracking"] = config.EnableAutoRouteTracking,
            ["enableRequestHeaderTracking"] = config.EnableRequestHeaderTracking,
            ["enableResponseHeaderTracking"] = config.EnableResponseHeaderTracking,
            ["enableDebug"] = config.EnableDebug,
            ["maxBatchSizeInBytes"] = config.MaxBatchSizeInBytes,
            ["maxBatchInterval"] = config.MaxBatchInterval,
            ["disableExceptionTracking"] = config.DisableExceptionTracking,
            ["disableTelemetry"] = config.DisableTelemetry,
            ["enableCorsCorrelation"] = config.EnableCorsCorrelation,
            ["disableFetchTracking"] = config.DisableFetchTracking,
            ["disableAjaxTracking"] = config.DisableAjaxTracking,
            ["enableUnhandledPromiseRejectionTracking"] = config.EnableUnhandledPromiseRejectionTracking
        } : new Dictionary<string, object>();

        _initialized = await module.InvokeAsync<bool>("initialize", connectionString, configDict);
    }

    public async Task TrackEventAsync(string name, Dictionary<string, string>? properties = null, Dictionary<string, double>? measurements = null)
    {
        var module = await _moduleTask.Value;
        await module.InvokeVoidAsync("trackEvent", name, properties, measurements);
    }

    public async Task TrackPageViewAsync(string? name = null, string? uri = null, Dictionary<string, string>? properties = null, Dictionary<string, double>? measurements = null)
    {
        var module = await _moduleTask.Value;
        await module.InvokeVoidAsync("trackPageView", name, uri, properties, measurements);
    }

    public async Task TrackExceptionAsync(Exception exception, SeverityLevel severityLevel = SeverityLevel.Error, Dictionary<string, string>? properties = null, Dictionary<string, double>? measurements = null)
    {
        var module = await _moduleTask.Value;
        await module.InvokeVoidAsync("trackException", exception.ToString(), (int)severityLevel, properties, measurements);
    }

    public async Task TrackTraceAsync(string message, SeverityLevel severityLevel = SeverityLevel.Information, Dictionary<string, string>? properties = null)
    {
        var module = await _moduleTask.Value;
        await module.InvokeVoidAsync("trackTrace", message, (int)severityLevel, properties);
    }

    public async Task TrackMetricAsync(string name, double average, int? sampleCount = null, double? min = null, double? max = null, Dictionary<string, string>? properties = null)
    {
        var module = await _moduleTask.Value;
        await module.InvokeVoidAsync("trackMetric", name, average, sampleCount, min, max, properties);
    }

    public async Task TrackDependencyAsync(string id, string name, double duration, bool success, int resultCode, string? type = null, string? data = null, string? target = null, Dictionary<string, string>? properties = null, Dictionary<string, double>? measurements = null)
    {
        var module = await _moduleTask.Value;
        await module.InvokeVoidAsync("trackDependency", id, name, duration, success, resultCode, type, data, target, properties, measurements);
    }

    public async Task SetAuthenticatedUserContextAsync(string authenticatedUserId, string? accountId = null, bool storeInCookie = false)
    {
        var module = await _moduleTask.Value;
        await module.InvokeVoidAsync("setAuthenticatedUserContext", authenticatedUserId, accountId, storeInCookie);
    }

    public async Task ClearAuthenticatedUserContextAsync()
    {
        var module = await _moduleTask.Value;
        await module.InvokeVoidAsync("clearAuthenticatedUserContext");
    }

    public async Task StartTrackPageAsync(string name)
    {
        var module = await _moduleTask.Value;
        await module.InvokeVoidAsync("startTrackPage", name);
    }

    public async Task StopTrackPageAsync(string name, string? url = null, Dictionary<string, string>? properties = null, Dictionary<string, double>? measurements = null)
    {
        var module = await _moduleTask.Value;
        await module.InvokeVoidAsync("stopTrackPage", name, url, properties, measurements);
    }

    public async Task FlushAsync()
    {
        var module = await _moduleTask.Value;
        await module.InvokeVoidAsync("flush");
    }

    public async ValueTask DisposeAsync()
    {
        if (_moduleTask.IsValueCreated)
        {
            var module = await _moduleTask.Value;
            await module.DisposeAsync();
        }
    }
}

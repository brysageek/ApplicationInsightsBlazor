namespace Brysageek.ApplicationInsights.Blazor.Wasm.Models;

public class ApplicationInsightsConfig
{
    public string? ConnectionString { get; set; }
    public bool EnableAutoRouteTracking { get; set; } = true;
    public bool EnableRequestHeaderTracking { get; set; } = false;
    public bool EnableResponseHeaderTracking { get; set; } = false;
    public bool EnableDebug { get; set; } = false;
    public int MaxBatchSizeInBytes { get; set; } = 10000;
    public int MaxBatchInterval { get; set; } = 15000;
    public bool DisableExceptionTracking { get; set; } = false;
    public bool DisableTelemetry { get; set; } = false;
    public bool EnableCorsCorrelation { get; set; } = false;
    public bool DisableFetchTracking { get; set; } = false;
    public bool DisableAjaxTracking { get; set; } = false;
    public bool EnableUnhandledPromiseRejectionTracking { get; set; } = false;
}

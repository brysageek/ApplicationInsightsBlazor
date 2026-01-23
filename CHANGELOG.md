# Changelog

All notable changes to this project will be documented in this file.

The format is based on [Keep a Changelog](https://keepachangelog.com/en/1.0.0/),
and this project adheres to [Semantic Versioning](https://semver.org/spec/v2.0.0.html).

## [1.0.0] - 2026-01-23

### Added
- Initial release of Brysageek.ApplicationInsights.Blazor.Wasm
- JavaScript interop for Application Insights JS SDK
- Core telemetry tracking services:
  - Event tracking with properties and measurements
  - Page view tracking (automatic and manual)
  - Exception tracking with severity levels
  - Trace logging
  - Custom metrics
  - Dependency tracking
- User context management (set/clear authenticated user)
- Configurable Application Insights settings
- Service collection extensions for easy DI registration
- Comprehensive documentation and examples
- Sample Blazor WASM application demonstrating usage
- NuGet package configuration

### Features
- Full support for Application Insights JavaScript SDK v3
- Async/await pattern for all telemetry operations
- Strongly-typed configuration options
- Support for custom properties and measurements
- Severity level enum for exceptions and traces
- Lazy loading of JavaScript modules
- Proper IAsyncDisposable implementation

### Documentation
- Comprehensive README with installation and usage instructions
- Detailed USAGE.md with code examples for all scenarios
- XML documentation comments on all public APIs
- Sample application with working examples

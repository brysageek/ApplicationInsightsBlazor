// Application Insights JavaScript Interop
export function initialize(connectionString, config) {
    if (!window.appInsights) {
        const snippet = {
            config: {
                connectionString: connectionString,
                ...config
            }
        };

        const init = new Microsoft.ApplicationInsights.ApplicationInsights(snippet);
        window.appInsights = init.loadAppInsights();
        window.appInsights.trackPageView();
        
        return true;
    }
    return false;
}

export function trackEvent(name, properties, measurements) {
    if (window.appInsights) {
        window.appInsights.trackEvent({ name: name }, properties, measurements);
    }
}

export function trackPageView(name, uri, properties, measurements) {
    if (window.appInsights) {
        window.appInsights.trackPageView({
            name: name,
            uri: uri
        }, properties, measurements);
    }
}

export function trackException(exception, severityLevel, properties, measurements) {
    if (window.appInsights) {
        window.appInsights.trackException({
            exception: new Error(exception),
            severityLevel: severityLevel
        }, properties, measurements);
    }
}

export function trackTrace(message, severityLevel, properties) {
    if (window.appInsights) {
        window.appInsights.trackTrace({
            message: message,
            severityLevel: severityLevel
        }, properties);
    }
}

export function trackMetric(name, average, sampleCount, min, max, properties) {
    if (window.appInsights) {
        window.appInsights.trackMetric({
            name: name,
            average: average,
            sampleCount: sampleCount,
            min: min,
            max: max
        }, properties);
    }
}

export function trackDependency(id, name, duration, success, resultCode, type, data, target, properties, measurements) {
    if (window.appInsights) {
        window.appInsights.trackDependencyData({
            id: id,
            name: name,
            duration: duration,
            success: success,
            responseCode: resultCode,
            type: type,
            data: data,
            target: target
        }, properties, measurements);
    }
}

export function setAuthenticatedUserContext(authenticatedUserId, accountId, storeInCookie) {
    if (window.appInsights) {
        window.appInsights.setAuthenticatedUserContext(authenticatedUserId, accountId, storeInCookie);
    }
}

export function clearAuthenticatedUserContext() {
    if (window.appInsights) {
        window.appInsights.clearAuthenticatedUserContext();
    }
}

export function startTrackPage(name) {
    if (window.appInsights) {
        window.appInsights.startTrackPage(name);
    }
}

export function stopTrackPage(name, url, properties, measurements) {
    if (window.appInsights) {
        window.appInsights.stopTrackPage(name, url, properties, measurements);
    }
}

export function flush() {
    if (window.appInsights) {
        window.appInsights.flush();
    }
}

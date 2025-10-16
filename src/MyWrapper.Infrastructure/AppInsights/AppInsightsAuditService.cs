using Microsoft.ApplicationInsights;
using Microsoft.ApplicationInsights.DataContracts;

namespace MyWrapper.Infrastructure.AppInsights;
public interface IAuditService
{
    Task LogActivityAsync(string eventName, string sourceType, string? subjectId, object? details, string? correlationId);
}

public class AppInsightsAuditService : IAuditService
{
    private readonly TelemetryClient _tc;
    public AppInsightsAuditService(TelemetryClient tc) { _tc = tc; }

    public Task LogActivityAsync(string eventName, string sourceType, string? subjectId, object? details, string? correlationId)
    {
        var props = new Dictionary<string,string?>
        {
            {"SourceType", sourceType},
            {"SubjectId", subjectId},
            {"CorrelationId", correlationId}
        };
        _tc.TrackEvent(eventName, props);
        return Task.CompletedTask;
    }
}

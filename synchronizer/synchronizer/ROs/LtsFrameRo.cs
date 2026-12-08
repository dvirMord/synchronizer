using System.Text.Json.Serialization;

namespace Synchronizer.ROs;
public class LtsFrameRo
{
    [JsonPropertyName("Telemetry")]
    public TelemetryRo? Telemetry { get; init; }

    [JsonPropertyName("TelemetryUtc")]
    public DateTimeOffset TelemetryUtc { get; init; }

    [JsonPropertyName("GapMs")]
    public double GapMs { get; init; }
}

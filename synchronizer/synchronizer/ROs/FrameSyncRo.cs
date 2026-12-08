namespace Synchronizer.ROs;
public class FrameSyncRo
{
    public required string DroneId { get; init; }
    public required DateTimeOffset FrameUtc { get; init; }

    public required int SelectedPixelX { get; init; }
    public required int SelectedPixelY { get; init; }
    public required int ImageWidth { get; init; }
    public required int ImageHeight { get; init; }

    public TelemetryRo? Telemetry { get; init; }
    public required DateTimeOffset TelemetryUtc { get; init; }
    public required double GapMs { get; init; }
}

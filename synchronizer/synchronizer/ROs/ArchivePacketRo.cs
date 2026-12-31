namespace Synchronizer.ROs;

public class ArchivePacketRo
{
    public required DateTimeOffset ArrivalUtc { get; init; }
    public required TelemetryRo Telemetry { get; init; }
}

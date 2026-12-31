using Synchronizer.ROs;

namespace Synchronizer.Interfaces;
public interface ILtsClient
{
    public Task<TelemetryFrameRo?> LookupFrameAsync(string droneId , DateTimeOffset utc, CancellationToken ct = default);
}

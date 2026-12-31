using Synchronizer.ROs;

namespace Synchronizer.Interfaces;

public interface IArchiveClient
{
    public Task<TelemetryFrameRo?> LookupFrameAsync(string droneId, DateTimeOffset utc, CancellationToken ct = default);
}

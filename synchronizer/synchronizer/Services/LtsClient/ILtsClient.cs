using Synchronizer.ROs;

namespace Synchronizer.Interfaces;
public interface ILtsClient
{
    public Task<LtsFrameRo?> LookupFrameAsync(string droneId , DateTimeOffset utc, CancellationToken ct = default);
}

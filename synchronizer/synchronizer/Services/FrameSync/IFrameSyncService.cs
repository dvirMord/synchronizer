using Synchronizer.DTOs;
using Synchronizer.ROs;

namespace Synchronizer.Interfaces;
public interface IFrameSyncService
{
    public Task<FrameSyncRo?> SyncFrameAsync(FrameSyncRequestDto request, CancellationToken ct);
}

using Synchronizer.DTOs;
using Synchronizer.ROs;
using Synchronizer.Interfaces;
using static Synchronizer.Constants.Constants;

namespace Synchronizer.Services;
public class FrameSyncService: IFrameSyncService
{
    private readonly ILtsClient _ltsClient;
    private readonly IArchiveClient _archiveClient;
    private readonly ILogger<FrameSyncService> _logger;
    public FrameSyncService(ILtsClient ltsClient, IArchiveClient archiveClient, ILogger<FrameSyncService> logger)
    {
        _ltsClient = ltsClient;
        _archiveClient = archiveClient;
        _logger = logger;
    }
    public async Task<FrameSyncRo?> SyncFrameAsync(FrameSyncRequestDto request, CancellationToken ct)
    {
        DateTimeOffset frameUtc = request.SegmentPdt.AddSeconds(request.OffsetSeconds);

        TelemetryFrameRo? frame = await this.LookupFrameAsync(request.DroneId, request.Source, frameUtc, ct);
        if(frame == null)
        {
            return null;
        }

        FrameSyncRo response = BuildResponse(request, frameUtc, frame);
        this._logger.LogInformation(FrameSyncMessages.FrameMatched, response.DroneId, response.FrameUtc, response.GapMs);
        return response;
    }

    private async Task<TelemetryFrameRo?> LookupFrameAsync(string droneId, FrameSource source, DateTimeOffset frameUtc, CancellationToken ct)
    {
        if (source == FrameSource.Archive)
        {
            return await this._archiveClient.LookupFrameAsync(droneId, frameUtc, ct);
        }

        return await this._ltsClient.LookupFrameAsync(droneId, frameUtc, ct);
    }

    private static FrameSyncRo BuildResponse(FrameSyncRequestDto request, DateTimeOffset frameUtc, TelemetryFrameRo telemetryFrame)
    {
        return new FrameSyncRo
        {
            DroneId = request.DroneId,
            FrameUtc = frameUtc,
            SelectedPixelX = request.SelectedPixelX,
            SelectedPixelY = request.SelectedPixelY,
            ImageWidth = request.ImageWidth,
            ImageHeight = request.ImageHeight,
            Telemetry = telemetryFrame.Telemetry,
            TelemetryUtc = telemetryFrame.TelemetryUtc,
            GapMs = (frameUtc - telemetryFrame.TelemetryUtc).TotalMilliseconds
        };
    }
}

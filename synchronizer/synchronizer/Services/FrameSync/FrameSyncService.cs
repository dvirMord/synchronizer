using Synchronizer.DTOs;
using Synchronizer.ROs;
using Synchronizer.Interfaces;
using static Synchronizer.Constants.Constants;

namespace Synchronizer.Services;
public class FrameSyncService: IFrameSyncService
{
    private readonly ILtsClient _ltsClient;
    private readonly ILogger<FrameSyncService> _logger;
    public FrameSyncService(ILtsClient ltsClient, ILogger<FrameSyncService> logger)
    {
        _ltsClient = ltsClient;
        _logger = logger;
    }
    public async Task<FrameSyncRo?> SyncFrameAsync(FrameSyncRequestDto request, CancellationToken ct)
    {
        DateTimeOffset frameUtc = request.SegmentPdt.AddSeconds(request.OffsetSeconds);

        LtsFrameRo? frame = await this._ltsClient.LookupFrameAsync(request.DroneId, frameUtc,ct);
        if(frame == null)
        {
            return null;
        }

        FrameSyncRo response = BuildResponse(request, frameUtc, frame);
        this._logger.LogInformation(FrameSyncMessages.FrameMatched, response.DroneId, response.FrameUtc, response.GapMs);
        return response;
    }

    private static FrameSyncRo BuildResponse(FrameSyncRequestDto request, DateTimeOffset frameUtc, LtsFrameRo ltsFrame)
    {
        return new FrameSyncRo
        {
            DroneId = request.DroneId,
            FrameUtc = frameUtc,
            SelectedPixelX = request.SelectedPixelX,
            SelectedPixelY = request.SelectedPixelY,
            ImageWidth = request.ImageWidth,
            ImageHeight = request.ImageHeight,
            Telemetry = ltsFrame.Telemetry,
            TelemetryUtc = ltsFrame.TelemetryUtc,
            GapMs = (frameUtc - ltsFrame.TelemetryUtc).TotalMilliseconds
        };
    }
}

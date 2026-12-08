using Microsoft.AspNetCore.Mvc;
using Synchronizer.Interfaces;
using Synchronizer.ROs;
using Synchronizer.DTOs;
using static Synchronizer.Constants.Constants;

namespace Synchronizer.Controllers;

[ApiController]
[Route(SyncApi.Route)]
public class FrameSyncController : ControllerBase
{
    private readonly IFrameSyncService _frameSyncService;

    public FrameSyncController(IFrameSyncService frameSyncService)
    {
        this._frameSyncService = frameSyncService;
    }

    [HttpPost(SyncApi.FrameEndpoint)]
    public async Task<IActionResult> SyncFrame([FromBody] FrameSyncRequestDto request, CancellationToken ct)
    {
        FrameSyncRo? frame = await this._frameSyncService.SyncFrameAsync(request, ct);
        if (frame == null)
        {
            return NotFound(new { message = string.Format(FrameSyncMessages.NoTelemetry, request.DroneId) });
        }

        return Ok(frame);
    }
}
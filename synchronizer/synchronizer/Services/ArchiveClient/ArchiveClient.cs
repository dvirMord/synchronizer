using System.Net;
using Synchronizer.Interfaces;
using Synchronizer.ROs;
using static Synchronizer.Constants.Constants;

namespace Synchronizer.Services;

public class ArchiveClient : IArchiveClient
{
    private readonly HttpClient _httpClient;
    private readonly ILogger<ArchiveClient> _logger;

    public ArchiveClient(HttpClient httpClient, ILogger<ArchiveClient> logger)
    {
        this._httpClient = httpClient;
        this._logger = logger;
    }

    public async Task<TelemetryFrameRo?> LookupFrameAsync(string droneId, DateTimeOffset utc, CancellationToken ct = default)
    {
        ArchiveAroundRo? around = await this.GetAroundAsync(droneId, utc, ct);
        ArchivePacketRo? closest = FindClosest(around, utc);
        if (around == null || closest == null)
        {
            this._logger.LogWarning(ArchiveClientMessages.FrameNotFound, droneId, utc);
            return null;
        }

        double gapMs = GapFrom(closest, utc).TotalMilliseconds;
        // the same rule as in LTS: a bigger gap means that packets are missing
        if (around.UsualIntervalMs == null || gapMs > around.UsualIntervalMs)
        {
            this._logger.LogWarning(ArchiveClientMessages.TooFar, droneId, utc, gapMs, around.UsualIntervalMs);
            return null;
        }

        return new TelemetryFrameRo
        {
            Telemetry = closest.Telemetry,
            TelemetryUtc = closest.ArrivalUtc,
            GapMs = gapMs
        };
    }

    private async Task<ArchiveAroundRo?> GetAroundAsync(string droneId, DateTimeOffset utc, CancellationToken ct)
    {
        // escaped, otherwise the + in +00:00 reaches ArchiveService as a space
        string utcText = Uri.EscapeDataString(utc.ToString(ArchiveApi.UtcFormat));

        HttpResponseMessage response = await this._httpClient.GetAsync(
            string.Format(ArchiveApi.AroundRoute, Uri.EscapeDataString(droneId), utcText), ct);

        if (response.StatusCode == HttpStatusCode.NotFound)
        {
            return null;
        }
        response.EnsureSuccessStatusCode();

        return await response.Content.ReadFromJsonAsync<ArchiveAroundRo>(ct);
    }

    private static ArchivePacketRo? FindClosest(ArchiveAroundRo? around, DateTimeOffset utc)
    {
        ArchivePacketRo? before = around?.Before;
        ArchivePacketRo? after = around?.After;
        if (before == null || after == null)
        {
            return before ?? after;
        }

        return GapFrom(before, utc) <= GapFrom(after, utc) ? before : after;
    }

    private static TimeSpan GapFrom(ArchivePacketRo packet, DateTimeOffset utc)
    {
        return (packet.ArrivalUtc - utc).Duration();
    }
}

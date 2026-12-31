using Synchronizer.Interfaces;
using Synchronizer.ROs;
using System.Net;
using static Synchronizer.Constants.Constants;

namespace Synchronizer.Services;

public class LtsClient : ILtsClient
{
    private readonly HttpClient _httpClient;
    private readonly ILogger<LtsClient> _logger;

    public LtsClient(HttpClient httpClient, ILogger<LtsClient> logger)
    {
        _httpClient = httpClient;
        _logger = logger;
    }

    public async Task<TelemetryFrameRo?> LookupFrameAsync(string droneId, DateTimeOffset utc, CancellationToken ct = default)
    {
        // escaped, otherwise the + in +00:00 reaches LTS as a space
        string utcText = Uri.EscapeDataString(utc.ToString(LtsApi.UtcFormat));

        HttpResponseMessage response = await this._httpClient.GetAsync(
            string.Format(LtsApi.FrameRoute, Uri.EscapeDataString(droneId), utcText), ct);

        if (response.StatusCode == HttpStatusCode.NotFound)
        {
            this._logger.LogWarning(LtsClientMessages.FrameNotFound, droneId, utc);
            return null;
        }
        response.EnsureSuccessStatusCode();

        TelemetryFrameRo? ltsFrame = await response.Content.ReadFromJsonAsync<TelemetryFrameRo>(ct);
        if (ltsFrame == null)
        {
            this._logger.LogWarning(LtsClientMessages.EmptyResponse, droneId, utc);
        }
        return ltsFrame;
    }
}

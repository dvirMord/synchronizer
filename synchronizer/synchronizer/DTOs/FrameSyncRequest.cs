using System.ComponentModel.DataAnnotations;

namespace synchronizer.DTOs;
public class FrameSyncRequest
{
    public required string DroneId { get; init; }
    public required DateTimeOffset SegmentPdt { get; init; }

    [Range(0, double.MaxValue)]
    public required double OffsetSeconds { get; init; }

    [Range(0, int.MaxValue)]
    public required int PixelX { get; init; }

    [Range(0, int.MaxValue)]
    public required int PixelY { get; init; }

    [Range(1, int.MaxValue)]
    public required int ImageWidth { get; init; }

    [Range(1, int.MaxValue)]
    public required int ImageHeight { get; init; }
}
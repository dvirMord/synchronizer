using System.ComponentModel.DataAnnotations;
using static Synchronizer.Constants.Constants;

namespace Synchronizer.DTOs;
public class FrameSyncRequestDto : IValidatableObject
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

    // runs after [Range]; a bad field here also returns 400
    public IEnumerable<ValidationResult> Validate(ValidationContext validationContext)
    {
        if (PixelX >= ImageWidth)
        {
            yield return new ValidationResult(
                string.Format(ValidationMessages.PixelOutsideImage, nameof(PixelX), PixelX, nameof(ImageWidth), ImageWidth),
                [nameof(PixelX)]);
        }

        if (PixelY >= ImageHeight)
        {
            yield return new ValidationResult(
                string.Format(ValidationMessages.PixelOutsideImage, nameof(PixelY), PixelY, nameof(ImageHeight), ImageHeight),
                [nameof(PixelY)]);
        }
    }
}

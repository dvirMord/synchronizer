using System.ComponentModel.DataAnnotations;
using static Synchronizer.Constants.Constants;

namespace Synchronizer.DTOs;
public class FrameSyncRequestDto : IValidatableObject
{
    public required string DroneId { get; init; }
    public required DateTimeOffset SegmentPdt { get; init; }

    [Range(0, ValidationLimits.MaxOffsetSeconds)]
    public required double OffsetSeconds { get; init; }

    [Range(0, ValidationLimits.MaxPixelIndex)]
    public required int SelectedPixelX { get; init; }

    [Range(0, ValidationLimits.MaxPixelIndex)]
    public required int SelectedPixelY { get; init; }

    [Range(1, ValidationLimits.MaxImageDimension)]
    public required int ImageWidth { get; init; }

    [Range(1, ValidationLimits.MaxImageDimension)]
    public required int ImageHeight { get; init; }

    // runs after [Range]; a bad field here also returns 400
    public IEnumerable<ValidationResult> Validate(ValidationContext validationContext)
    {
        if (SelectedPixelX >= ImageWidth)
        {
            yield return new ValidationResult(
                string.Format(ValidationMessages.PixelOutsideImage, nameof(SelectedPixelX), SelectedPixelX, nameof(ImageWidth), ImageWidth),
                [nameof(SelectedPixelX)]);
        }

        if (SelectedPixelY >= ImageHeight)
        {
            yield return new ValidationResult(
                string.Format(ValidationMessages.PixelOutsideImage, nameof(SelectedPixelY), SelectedPixelY, nameof(ImageHeight), ImageHeight),
                [nameof(SelectedPixelY)]);
        }
    }
}

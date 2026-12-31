using System.ComponentModel.DataAnnotations;
using static Synchronizer.Constants.Constants;

namespace Synchronizer.DTOs;
public class FrameSyncRequestDto : IValidatableObject
{
    public required string DroneId { get; init; }
    public required FrameSource Source { get; init; }

    // the start time of the live segment, or of the recording
    public required DateTimeOffset SegmentPdt { get; init; }

    [Range(0, ValidationLimits.MaxArchiveOffsetSeconds)]
    public required double OffsetSeconds { get; init; }

    [Range(0, ValidationLimits.MaxPixelIndex)]
    public required int SelectedPixelX { get; init; }

    [Range(0, ValidationLimits.MaxPixelIndex)]
    public required int SelectedPixelY { get; init; }

    [Range(1, ValidationLimits.MaxImageDimension)]
    public required int ImageWidth { get; init; }

    [Range(1, ValidationLimits.MaxImageDimension)]
    public required int ImageHeight { get; init; }

    // ASP.NET calls this by itself before the controller; any error returns 400
    public IEnumerable<ValidationResult> Validate(ValidationContext validationContext)
    {
        List<ValidationResult> errors = new List<ValidationResult>();

        if (Source == FrameSource.Live && OffsetSeconds > ValidationLimits.MaxLiveOffsetSeconds)
        {
            errors.Add(new ValidationResult(ValidationMessages.LiveOffsetTooLong));
        }

        if (SelectedPixelX >= ImageWidth)
        {
            errors.Add(new ValidationResult(ValidationMessages.PixelXOutsideImage));
        }

        if (SelectedPixelY >= ImageHeight)
        {
            errors.Add(new ValidationResult(ValidationMessages.PixelYOutsideImage));
        }

        return errors;
    }
}

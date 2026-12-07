namespace Synchronizer.ROs;
public class TelemetryRo
{
    public double? SensorLatitude { get; set; }
    public double? SensorLongitude { get; set; }
    public double? SensorAltitudeMeters { get; set; }
    public double? PlatformHeadingDeg { get; set; }
    public double? PlatformPitchDeg { get; set; }
    public double? PlatformRollDeg { get; set; }
    public double? GimbalAzimuthDeg { get; set; }
    public double? GimbalElevationDeg { get; set; }
    public double? FrameCenterLatitude { get; set; }
    public double? FrameCenterLongitude { get; set; }
    public double? FrameCenterElevation { get; set; }
}

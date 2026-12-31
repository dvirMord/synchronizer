namespace Synchronizer.Constants;

public static class Constants
{
    public static class SwaggerConfig
    {
        public const string Title = "Synchronizer API";
        public const string Version = "v1";
        public const string Description = "Matches a video frame to the drone telemetry of the same moment";
        public const string Endpoint = "/swagger/v1/swagger.json";
        public const string RoutePrefix = "";
        public const string LocalUrl = "http://localhost:5150";
    }

    public static class Logging
    {
        public const string SwaggerUrl = "Swagger UI is running at: {0}";
        public const string ApplicationStarting = "Synchronizer API is starting...";
        public const string ApplicationStarted = "Synchronizer API started successfully";
        public const string EnvironmentDev = "Running in Development mode";
        public const string EnvironmentProd = "Running in Production mode";
    }

    public static class LtsApi
    {
        public const string BaseUrlKey = "LtsApi:BaseUrl";
        public const string FrameRoute = "api/lts/v1/frame?droneId={0}&utc={1}";

        // round-trip format - keeps the milliseconds and the +00:00 offset
        public const string UtcFormat = "O";
    }

    public static class ArchiveApi
    {
        public const string BaseUrlKey = "ArchiveApi:BaseUrl";
        public const string AroundRoute = "api/archive/v1/telemetry/around?droneId={0}&utc={1}";

        // round-trip format - keeps the milliseconds and the +00:00 offset
        public const string UtcFormat = "O";
    }

    public static class ArchiveLookup
    {
        // the slowest drone sends one packet per second
        public const double MaxGapMs = 1000;
    }

    public static class ConfigMessages
    {
        public const string MissingConfigKey = "Missing configuration key: {0}";
    }

    public static class ValidationLimits
    {
        // 8K - no drone camera sends a bigger frame
        public const int MaxImageDimension = 8192;
        public const int MaxPixelIndex = MaxImageDimension - 1;
         
        // a Wowza segment is a few seconds long
        public const double MaxLiveOffsetSeconds = 60;

        // a recording is one file of 30 minutes
        public const double MaxArchiveOffsetSeconds = 3600;
    }

    public static class ValidationMessages
    {
        public const string LiveOffsetTooLong = "OffsetSeconds is too long for a live frame";
        public const string PixelXOutsideImage = "SelectedPixelX must be smaller than ImageWidth";
        public const string PixelYOutsideImage = "SelectedPixelY must be smaller than ImageHeight";
    }

    public static class LtsClientMessages
    {
        public const string FrameNotFound = "LTS has no telemetry for drone {DroneId} at {Utc:O}";
        public const string EmptyResponse = "LTS answered drone {DroneId} at {Utc:O} with an empty body";
    }

    public static class ArchiveClientMessages
    {
        public const string FrameNotFound = "The archive has no telemetry for drone {DroneId} near {Utc:O}";
        public const string TooFar = "The closest telemetry in the archive for drone {DroneId} at {Utc:O} is {GapMs:F0} ms away, too far to use";
    }

    public static class SyncApi
    {
        public const string Route = "api/sync/v1";
        public const string FrameEndpoint = "frame";
    }

    public static class FrameSyncMessages
    {
        public const string NoTelemetry = "No telemetry for drone {0} at this frame";
        public const string FrameMatched = "Frame of drone {DroneId} at {FrameUtc:O} matched telemetry {GapMs:F0} ms away";
    }
}

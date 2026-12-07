namespace synchronizer.Constants;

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
}

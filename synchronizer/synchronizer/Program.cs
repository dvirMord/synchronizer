using static Synchronizer.Constants.Constants;
using static Synchronizer.Constants.Constants.Logging;
using Synchronizer.Interfaces;
using Synchronizer.Services;


var builder = WebApplication.CreateBuilder(args);

// Add services
string ltsBaseUrl = builder.Configuration[LtsApi.BaseUrlKey]
    ?? throw new InvalidOperationException(string.Format(ConfigMessages.MissingConfigKey, LtsApi.BaseUrlKey));

builder.Services.AddHttpClient<ILtsClient, LtsClient>(client =>
    client.BaseAddress = new Uri(ltsBaseUrl));
builder.Services.AddScoped<IFrameSyncService, FrameSyncService>();
builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(options =>
{
    options.SwaggerDoc(SwaggerConfig.Version, new()
    {
        Title = SwaggerConfig.Title,
        Version = SwaggerConfig.Version,
        Description = SwaggerConfig.Description
    });
});

// Configure logging
builder.Logging.ClearProviders();
builder.Logging.AddConsole();
builder.Logging.AddDebug();

var app = builder.Build();
var logger = app.Services.GetRequiredService<ILogger<Program>>();

logger.LogInformation(ApplicationStarting);
logger.LogInformation(app.Environment.IsDevelopment() ? EnvironmentDev : EnvironmentProd);

// Configure HTTP pipeline
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI(options =>
    {
        options.SwaggerEndpoint(SwaggerConfig.Endpoint, $"{SwaggerConfig.Title} {SwaggerConfig.Version}");
        options.RoutePrefix = SwaggerConfig.RoutePrefix;
    });

    logger.LogInformation(SwaggerUrl, SwaggerConfig.LocalUrl);
}

app.MapControllers();

logger.LogInformation(ApplicationStarted);

app.Run();

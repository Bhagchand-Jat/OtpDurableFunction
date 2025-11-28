using Microsoft.Azure.Functions.Worker;
using Microsoft.Azure.Functions.Worker.Builder;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using OtpDurableFunction.Application.Interfaces;
using OtpDurableFunction.Infrastructure;

var builder = FunctionsApplication.CreateBuilder(args);

builder.Services.AddOtpServices(builder.Configuration);

var serviceProvider = builder.Services.BuildServiceProvider();
var logger = serviceProvider.GetRequiredService<ILoggerFactory>()
                            .CreateLogger("Startup");

try
    {
    var envValidator = serviceProvider.GetService<IEnvironmentValidator>();
    envValidator?.Validate();

    logger.LogInformation("Environment variables validated successfully.");
    }
catch (Exception ex)
    {
    logger.LogCritical(ex, "Environment validation failed. Function app will not start.");
    throw;
    }

builder.ConfigureFunctionsWebApplication();

builder.Services
    .AddApplicationInsightsTelemetryWorkerService()
    .ConfigureFunctionsApplicationInsights();

builder.Build().Run();

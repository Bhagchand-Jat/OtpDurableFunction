using Google.Protobuf.WellKnownTypes;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Options;
using OtpDurableFunction.Application.Interfaces;
using OtpDurableFunction.Application.Services;
using OtpDurableFunction.Infrastructure.Dataverse;

namespace OtpDurableFunction.Infrastructure
    {
    public static class ServiceRegistration
        {
        public static IServiceCollection AddOtpServices(this IServiceCollection services, IConfiguration configuration)
            {
            services.AddMemoryCache();

            services.Configure<DataverseOptions>(opts =>
            {
                opts.TenantId = configuration["TENANT_ID"] ?? string.Empty;
                opts.ClientId = configuration["CLIENT_ID"] ?? string.Empty;
                opts.ClientSecret = configuration["CLIENT_SECRET"] ?? string.Empty;
                opts.Url = configuration["DATAVERSE_URL"] ?? string.Empty;
                opts.AutoCreateMissingLookups = true;
            });


            services.AddSingleton<IEnvironmentValidator, EnvironmentValidator>();

            services.AddScoped<IDataverseRepository>(sp =>
            {
                var logger = sp.GetRequiredService<Microsoft.Extensions.Logging.ILogger<DataverseRepository>>();
                var options = sp.GetRequiredService<IOptions<DataverseOptions>>().Value;
                var cache = sp.GetRequiredService<Microsoft.Extensions.Caching.Memory.IMemoryCache>();
                return new DataverseRepository(logger, options, cache);
            });

            services.AddScoped<ILookupService, LookupService>();
            services.AddScoped<IProcessingService, OtpProcessingService>();
            services.AddScoped<IInputProcessingService, InputProcessingService>();
            services.AddScoped<ILogProcessingService, LogProcessingService>();



            return services;
            }
        }
    }

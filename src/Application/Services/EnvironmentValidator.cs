using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;
using OtpDurableFunction.Application.Interfaces;

namespace OtpDurableFunction.Application.Services
    {
    public class EnvironmentValidator : IEnvironmentValidator
        {
        private readonly IConfiguration _config;
        private readonly ILogger<EnvironmentValidator> _logger;

        public EnvironmentValidator(IConfiguration config, ILogger<EnvironmentValidator> logger)
            {
            _config = config ?? throw new ArgumentNullException(nameof(config));
            _logger = logger ?? throw new ArgumentNullException(nameof(logger));
            }

        public void Validate()
            {
            string[] requiredKeys =
            {
                "TENANT_ID",
                "CLIENT_ID",
                "CLIENT_SECRET",
                "DATAVERSE_URL"
            };

            var missing = new List<string>();

            foreach (var key in requiredKeys)
                {
                var value = _config[key];
                if (string.IsNullOrWhiteSpace(value))
                    missing.Add(key);
                }

            if (missing.Count > 0)
                {
                var message = $"Missing required environment variables: {string.Join(", ", missing)}";
                _logger.LogCritical(message);
                throw new InvalidOperationException(message);
                }

            _logger.LogInformation("All required environment variables validated successfully.");
            }
        }
    }

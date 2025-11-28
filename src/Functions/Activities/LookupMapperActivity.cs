using Microsoft.Azure.Functions.Worker;
using Microsoft.Extensions.Logging;
using OtpDurableFunction.Application.Interfaces;
using OtpDurableFunction.Domain.Exceptions;
using OtpDurableFunction.Domain.Models;

namespace OtpDurableFunction.Functions.Activities
    {
    public class LookupMapperActivity
        {
        private readonly ILookupService _lookupService;
        private readonly ILogger<LookupMapperActivity> _logger;

        public LookupMapperActivity(ILookupService lookupService, ILogger<LookupMapperActivity> logger)
            {
            _lookupService = lookupService;
            _logger = logger;
            }

        [Function(nameof(LookupMapperActivity))]
        public async Task<IDictionary<string, IDictionary<string, Guid>>> Run([ActivityTrigger] LookupActivityInput lookupInput)
            {
            _logger.LogInformation("LookupMapperActivity invoked.");

            if (lookupInput == null)
                {
                _logger.LogWarning("LookupActivityInput was null.");
                return new Dictionary<string, IDictionary<string, Guid>>(StringComparer.OrdinalIgnoreCase);
                }

            if (string.IsNullOrWhiteSpace(lookupInput.AlternateKeyName))
                {
                throw new LookupResolutionException(
                    lookupInput.EntityName,
                    lookupInput.AlternateKeyName,
                    $"Alternate key not found for entity '{lookupInput.EntityName}'."
                );
                }
            try
                {

                var lookups = await _lookupService.ResolveOrCreateLookupsAsync(lookupInput);

                return new Dictionary<string, IDictionary<string, Guid>>
            {
                { lookupInput.EntityName, lookups }
            };
                }
            catch (Exception ex)
                {
                throw new LookupResolutionException(
                    lookupInput.EntityName,
                    lookupInput.AlternateKeyName,
                    $"Lookup resolution failed for entity '{lookupInput.EntityName}': {ex.Message}"
                );
                }
            }
        }
    }

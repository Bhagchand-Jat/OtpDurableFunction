using Microsoft.Azure.Functions.Worker;
using Microsoft.Extensions.Logging;
using OtpDurableFunction.Application.Interfaces;
using OtpDurableFunction.Domain.Exceptions;
using OtpDurableFunction.Domain.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OtpDurableFunction.Functions.Activities
    {
    public class AlternateKeyMetadataActivity
        {
        private readonly ILookupService _lookupService;
        private readonly ILogger<AlternateKeyMetadataActivity> _logger;
        public AlternateKeyMetadataActivity(ILookupService lookupService, ILogger<AlternateKeyMetadataActivity> logger)
            {
            _lookupService = lookupService;
            _logger = logger;
            }

        [Function(nameof(AlternateKeyMetadataActivity))]
        public async Task<IDictionary<string, string>> Run([ActivityTrigger] string[] lookupEntities)
            {
            _logger.LogInformation("AlternateKeyMetadataActivity invoked.");

            try
                {
                if (lookupEntities == null || lookupEntities.Length == 0)
                    {
                    _logger.LogWarning("No lookup entities provided.");
                    return new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);
                    }

                var keyMap = await _lookupService.GetAlternateKeysMetadataAsync(lookupEntities);

                foreach (var entity in lookupEntities)
                    {
                    if (!keyMap.TryGetValue(entity, out var altKey) ||
                        string.IsNullOrWhiteSpace(altKey))
                        {
                        throw new AlternateKeyMissingException(
                            entity,
                            altKey,
                            $"Alternate key not configured for entity '{entity}'. " +
                            $"Please define an alternate key in Dataverse."
                        );
                        }
                    }

                return keyMap;
                }
            catch (AlternateKeyMissingException)
                {
                throw;
                }
            catch (Exception ex)
                {
                throw new AlternateKeyMissingException(
                    string.Join(",", lookupEntities ?? Array.Empty<string>()),
                    null,
                    $"Unexpected error retrieving alternate keys: {ex.Message}",
                    ex
                );
                }
            }
        }
    }

using Microsoft.Extensions.Logging;
using OtpDurableFunction.Application.Interfaces;
using OtpDurableFunction.Domain.Models;

namespace OtpDurableFunction.Application.Services
    {
    public class LookupService : ILookupService
        {
        private readonly IDataverseRepository _dataverse;
        private readonly ILogger<LookupService> _logger;

        public LookupService(IDataverseRepository dataverse, ILogger<LookupService> logger)
            {
            _dataverse = dataverse ?? throw new ArgumentNullException(nameof(dataverse));
            _logger = logger ?? throw new ArgumentNullException(nameof(logger));
            }

        public async Task<IDictionary<string, string>> GetAlternateKeysMetadataAsync(IEnumerable<string> entityNames, CancellationToken cancellationToken = default)
            {
            if (entityNames == null)
                throw new ArgumentNullException(nameof(entityNames));

            var alternateKeyMap = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);

            foreach (var entityName in entityNames)
                {
                if (string.IsNullOrWhiteSpace(entityName))
                    {
                    _logger.LogWarning("Entity name was empty—skipping alternate key lookup.");
                    continue;
                    }

                _logger.LogInformation("Fetching alternate key metadata for entity: {EntityName}", entityName);

                var key = await _dataverse.GetAlternateKeyNameAsync(entityName, cancellationToken);

                if (string.IsNullOrWhiteSpace(key))
                    {
                    _logger.LogError("No alternate key found for entity {EntityName}.", entityName);
                    throw new InvalidOperationException($"No alternate key found for entity {entityName}");
                    }

                alternateKeyMap[entityName] = key;
                _logger.LogInformation("Alternate key for entity {EntityName}: {Key}", entityName, key);
                }

            return alternateKeyMap;
            }

        public async Task<IDictionary<string, Guid>> ResolveOrCreateLookupsAsync(LookupActivityInput lookupInput, CancellationToken cancellationToken = default)
            {

            _logger.LogInformation(
                "Resolving lookups for entity {EntityName} using alternate key {AlternateKey}...",
                lookupInput.EntityName,
                lookupInput.AlternateKeyName);

            if (lookupInput.DataArray == null || lookupInput.DataArray.Count == 0)
                {
                _logger.LogWarning("LookupActivityInput.DataArray was empty.");
                return new Dictionary<string, Guid>();
                }

            var values = new HashSet<string>(StringComparer.OrdinalIgnoreCase);

            foreach (var row in lookupInput.DataArray)
                {
                foreach (var lookupColumn in lookupInput.LookupNames)
                    {
                    if (!row.TryGetValue(lookupColumn, out var rawValue))
                        continue;

                    var text = rawValue?.ToString()?.Trim();

                    if (!string.IsNullOrEmpty(text))
                        values.Add(text);
                    }
                }

            if (values.Count == 0)
                {
                _logger.LogWarning("No lookup values found for entity {EntityName}.", lookupInput.EntityName);
                return new Dictionary<string, Guid>();
                }

            var mappings = await _dataverse.ResolveOrCreateEntitiesAsync(
                lookupInput.EntityName,
                lookupInput.AlternateKeyName,
                values,
                cancellationToken);

            _logger.LogInformation(
                "Completed lookup resolution for {EntityName}: {Count} items resolved.",
                lookupInput.EntityName,
                mappings.Count);

            return mappings;
            }
        }
    }

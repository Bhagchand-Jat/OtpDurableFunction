using Microsoft.Extensions.Caching.Memory;
using Microsoft.Extensions.Logging;
using Microsoft.PowerPlatform.Dataverse.Client;
using Microsoft.Xrm.Sdk;
using Microsoft.Xrm.Sdk.Messages;
using Microsoft.Xrm.Sdk.Metadata;
using Microsoft.Xrm.Sdk.Query;
using OtpDurableFunction.Application.Interfaces;

namespace OtpDurableFunction.Infrastructure.Dataverse
    {
    public class DataverseRepository : IDataverseRepository
        {
        private readonly ILogger<DataverseRepository> _logger;
        private readonly ServiceClient _client;
        private readonly IMemoryCache _cache;
        private Guid? _cachedSfoTecBusinessUnitId;
        private const string BusinessUnitName = "SFOTEC";

        private static readonly TimeSpan CacheDuration = TimeSpan.FromHours(1);

        public DataverseRepository(
            ILogger<DataverseRepository> logger,
            DataverseOptions options,
            IMemoryCache cache)
            {
            _logger = logger ?? throw new ArgumentNullException(nameof(logger));
            _cache = cache ?? throw new ArgumentNullException(nameof(cache));

            var connction = $"AuthType=ClientSecret;Url={options.Url};ClientId={options.ClientId};" +
                       $"ClientSecret={options.ClientSecret};Authority=https://login.microsoftonline.com/{options.TenantId}/;";

            _client = new ServiceClient(connction);

            if (!_client.IsReady)
                throw new InvalidOperationException("Failed to connect to Dataverse.");

            _logger.LogInformation("Connected to Dataverse: {Url}", options.Url);
            }

        public Task<OrganizationResponse> ExecuteAsync(OrganizationRequest request, CancellationToken cancellationToken = default)
            {
            return _client.ExecuteAsync(request, cancellationToken);
            }

        public async Task<string?> GetAlternateKeyNameAsync(string entityLogicalName, CancellationToken cancellationToken = default)
            {
            var cacheKey = $"altkey:{entityLogicalName}";

            if (_cache.TryGetValue(cacheKey, out string? value))
                return value;

            var request = new RetrieveEntityRequest
                {
                LogicalName = entityLogicalName,
                EntityFilters = EntityFilters.Attributes
                };

            var response = (RetrieveEntityResponse)await _client.ExecuteAsync(request, cancellationToken);

            var metadata = response.EntityMetadata;

            if (metadata?.Keys == null || metadata?.Keys?.Length == 0)
                throw new Exception($"No alternate keys defined for entity: {entityLogicalName}");

            var key = metadata?.Keys[0].KeyAttributes.FirstOrDefault() ??
                throw new Exception($"Alternate key exists but key attributes not found for: {entityLogicalName}");
            _cache.Set(cacheKey, key, CacheDuration);

            return key;
            }

        public async Task<Dictionary<string, Guid>> ResolveOrCreateEntitiesAsync(
            string entityLogicalName,
            string alternateKeyName,
            IEnumerable<string> values,
            CancellationToken cancellationToken = default)
            {
            const int QueryBatchSize = 75;
            const int CreateBatchSize = 100;

            var normalizedValues = values
                .Where(value => !string.IsNullOrWhiteSpace(value))
                .Select(value => value.Trim())
                .Distinct()
                .ToList();

            var lookupMap = new Dictionary<string, Guid>(StringComparer.OrdinalIgnoreCase);

            if (normalizedValues.Count == 0)
                return lookupMap;

            var businessUnitId = await GetBusinessUnitIdAsync(BusinessUnitName, cancellationToken);

            foreach (var batch in normalizedValues.Chunk(QueryBatchSize))
                {
                if (cancellationToken.IsCancellationRequested)
                    return lookupMap;

                var keyFilter = new FilterExpression(LogicalOperator.Or);
                foreach (var val in batch)
                    keyFilter.AddCondition(alternateKeyName, ConditionOperator.Equal, val);

                var criteria = new FilterExpression(LogicalOperator.And);
                if (businessUnitId != Guid.Empty)
                    criteria.AddCondition("owningbusinessunit", ConditionOperator.Equal, businessUnitId);
                criteria.AddFilter(keyFilter);

                var query = new QueryExpression(entityLogicalName)
                    {
                    ColumnSet = new ColumnSet(alternateKeyName),
                    Criteria = criteria
                    };

                var fetched = await _client.RetrieveMultipleAsync(query, cancellationToken);

                foreach (var entity in fetched.Entities)
                    {
                    if (!entity.Contains(alternateKeyName))
                        continue;

                    var key = entity[alternateKeyName]?.ToString();
                    if (!string.IsNullOrWhiteSpace(key) && !lookupMap.ContainsKey(key))
                        lookupMap[key] = entity.Id;
                    }
                }

            var missingValues = normalizedValues.Where(v => !lookupMap.ContainsKey(v)).ToList();

            if (missingValues.Count == 0)
                return lookupMap;

            foreach (var createBatch in missingValues.Chunk(CreateBatchSize))
                {
                if (cancellationToken.IsCancellationRequested)
                    return lookupMap;

                var batchRequest = new ExecuteMultipleRequest
                    {
                    Settings = new ExecuteMultipleSettings
                        {
                        ContinueOnError = false,
                        ReturnResponses = true
                        },
                    Requests = new OrganizationRequestCollection()
                    };

                foreach (var value in createBatch)
                    {
                    var entity = new Entity(entityLogicalName)
                        {
                        [alternateKeyName] = value
                        };

                    batchRequest.Requests.Add(new CreateRequest { Target = entity });
                    }

                var orgResponse = await _client.ExecuteAsync(batchRequest, cancellationToken);

                if (orgResponse is not ExecuteMultipleResponse batchResponse)
                    throw new InvalidOperationException("ExecuteMultiple returned unexpected response type.");

                for (int i = 0; i < createBatch.Length; i++)
                    {
                    var responseItem = batchResponse.Responses[i];

                    if (responseItem.Fault != null)
                        throw new Exception(
                            $"Failed to create '{entityLogicalName}': {responseItem.Fault.Message}"
                        );

                    var createdId = ((CreateResponse)responseItem.Response).id;

                    lookupMap[createBatch.ElementAt(i)] = createdId;
                    }
                }
            return lookupMap;
            }

        public async Task<Guid> CreateEntityAsync(Entity entity, CancellationToken cancellationToken = default)
            {
            return await
                _client.CreateAsync(entity, cancellationToken);
            }

        public async Task<Guid> UpsertEntityByAlternateKeyAsync(string entityLogicalName, string alternateKeyName, object keyValue, Entity entity,
    CancellationToken cancellationToken = default)
            {
            string key = keyValue.ToString().Trim().ToUpperInvariant();

            var query = new QueryExpression(entityLogicalName)
                {
                ColumnSet = new ColumnSet(false),
                Criteria =
        {
            Conditions =
            {
                new ConditionExpression(alternateKeyName, ConditionOperator.Equal, key)
            }
        }
                };
            var existing = await _client.RetrieveMultipleAsync(query, cancellationToken);

            if (existing.Entities.Count > 0)
                {
                entity.Id = existing.Entities.First().Id;
                await _client.UpdateAsync(entity, cancellationToken);
                return entity.Id;
                }

            entity[alternateKeyName] = key;
            return await _client.CreateAsync(entity, cancellationToken);
            }

        private async Task<Guid> GetBusinessUnitIdAsync(string name, CancellationToken cancellation)
            {
            if (_cachedSfoTecBusinessUnitId.HasValue)
                return _cachedSfoTecBusinessUnitId.Value;

            var query = new QueryExpression("businessunit")
                {
                ColumnSet = new ColumnSet("businessunitid"),
                Criteria =
        {
            Conditions =
            {
                new ConditionExpression("name", ConditionOperator.Equal, name)
            }
        }
                };

            var result = await _client.RetrieveMultipleAsync(query, cancellation);

            if (!result.Entities.Any())
                throw new Exception($"Business Unit '{name}' not found in Dataverse.");

            _cachedSfoTecBusinessUnitId = result.Entities.First().Id;
            return _cachedSfoTecBusinessUnitId.Value;
            }

        public Task UpdateEntityAsync(Entity entity, Guid entityId, CancellationToken cancellationToken = default)
            {
            throw new NotImplementedException();
            }

        public Task<Guid> UploadNoteFileAsync(
            Guid regardingObjectId,
            string regardingObjectType,
            string fileName,
            byte[] fileContent,
            string mimeType = "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet",
            CancellationToken cancellationToken = default)
            {
            if (regardingObjectId == Guid.Empty)
                throw new ArgumentException("regardingObjectId cannot be empty.");

            if (string.IsNullOrWhiteSpace(regardingObjectType))
                throw new ArgumentException("regardingObjectType cannot be null or empty.");

            if (fileContent == null || fileContent.Length == 0)
                throw new ArgumentException("fileContent cannot be null or empty.");

            try
                {
                var note = new Entity("annotation")
                    {
                    ["subject"] = fileName,
                    ["filename"] = fileName,
                    ["mimetype"] = mimeType,
                    ["notetext"] = $"Attached file: {fileName}",
                    ["documentbody"] = Convert.ToBase64String(fileContent),
                    ["objectid"] = new EntityReference(regardingObjectType, regardingObjectId)
                    };

                return _client.CreateAsync(note, cancellationToken);
                }
            catch (Exception ex)
                {
                _logger.LogError(ex,
                    "Failed to upload note {FileName} for entity {Entity} ({Id})",
                    fileName, regardingObjectType, regardingObjectId);
                }
            throw new Exception("Failed to upload note file.");
            }


        //private async Task<T> ExecuteWithRetryAsync<T>(Func<Task<T>> operation, int maxRetries = 3)
        //    {
        //    int attempt = 0;

        //    while (true)
        //        {
        //        attempt++;

        //        try
        //            {
        //            return await operation();
        //            }
        //        catch (Exception ex) when (attempt < maxRetries)
        //            {
        //            if (IsTransient(ex))
        //                {
        //                _logger.LogWarning("Transient Dataverse error on attempt {Attempt}. Retrying... {Message}", attempt, ex.Message);
        //                await Task.Delay(TimeSpan.FromSeconds(Math.Pow(2, attempt)));
        //                continue;
        //                }

        //            throw;
        //            }
        //        }
        //    }

        //private bool IsTransient(Exception ex)
        //    {
        //    return ex.Message.Contains("429") ||
        //           ex.Message.Contains("rate limit") ||
        //           ex.Message.Contains("timeout", StringComparison.OrdinalIgnoreCase) ||
        //           ex.Message.Contains("503") ||
        //           ex.Message.Contains("502") ||
        //           ex.Message.Contains("500");
        //    }

        public void Dispose()
            {
            try { _client?.Dispose(); }
            catch
                {
                _logger.LogWarning("Failed to dispose Dataverse ServiceClient.");
                }
            }
        }
    }

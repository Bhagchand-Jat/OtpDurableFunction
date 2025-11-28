using Microsoft.Crm.Sdk.Messages;
using Microsoft.Extensions.Logging;
using Microsoft.Xrm.Sdk;
using Microsoft.Xrm.Sdk.Messages;
using Microsoft.Xrm.Sdk.Metadata;
using OtpDurableFunction.Application.Interfaces;
using OtpDurableFunction.Domain.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OtpDurableFunction.Application.Services
    {
    public class LogProcessingService : ILogProcessingService
        {

        private readonly IDataverseRepository _dataverse;
        private readonly ILogger<LookupService> _logger;

        public LogProcessingService(IDataverseRepository dataverse, ILogger<LookupService> logger)
            {
            _dataverse = dataverse ?? throw new ArgumentNullException(nameof(dataverse));
            _logger = logger ?? throw new ArgumentNullException(nameof(logger));
            }

        public async Task<ProcessLogModel> CreateLogEntityAsync(ProcessLogModel logModel)
            {
            var logEntity = MapToLogEntity(logModel);
            Guid id = await _dataverse.CreateEntityAsync(logEntity);
            logModel.LogId = id;
            return logModel;
            }

        public async Task<ProcessLogModel> UpdateLogEntityAsync(ProcessLogModel logModel)
            {
            await EnsureProcessLogEntityExistsAsync();
            var logEntity = MapToLogEntity(logModel);
            await _dataverse.UpdateEntityAsync(logEntity, logModel.LogId);
            return logModel;
            }

        public Task<Guid> UploadFileToNotesAsync(Guid logId, string fileName, byte[] fileContent, string mimeType)
            {
            return _dataverse.UploadNoteFileAsync(logId, "arp_processlog", fileName, fileContent, mimeType);
            }

        private static Entity MapToLogEntity(ProcessLogModel model)
            {
            var entity = new Entity("arp_processlog");

            entity["arp_name"] = model.Name;
            entity["arp_totalrecords"] = model.TotalRecords;
            entity["arp_success"] = model.Success;
            entity["arp_failed"] = model.Failed;
            entity["arp_status"] = model.Status;
            entity["arp_callbackurl"] = model.CallbackUrl;
            entity["arp_notifyemail"] = model.NotifyEmail;
            entity["arp_starttime"] = model.StartTime;
            entity["arp_endtime"] = model.EndTime;

            if (model.ErrorJson != null)
                entity["arp_errorjson"] = model.ErrorJson;

            if (model.SuccessJson != null)
                entity["arp_successjson"] = model.SuccessJson;

            return entity;
            }

        public async Task EnsureProcessLogEntityExistsAsync(CancellationToken cancellationToken = default)
            {
            const string entityLogicalName = "arp_processlog";
            const string entitySchemaName = "arp_processlog";
            const string primaryName = "arp_name";

            // 1) Check if entity exists
            try
                {
                var retrieveReq = new RetrieveEntityRequest
                    {
                    LogicalName = entityLogicalName,
                    EntityFilters = EntityFilters.Entity | EntityFilters.Attributes
                    };

                var retrieveResp = (RetrieveEntityResponse)await _dataverse.ExecuteAsync(retrieveReq, cancellationToken);

                if (retrieveResp?.EntityMetadata != null)
                    {
                    _logger.LogInformation("Entity '{Entity}' already exists.", entityLogicalName);
                    return;
                    }
                }
            catch (Exception ex)
                {
                // If the retrieve fails because entity doesn't exist, we'll create it.
                _logger.LogInformation("Entity '{Entity}' not found (or error). Will attempt create. {Message}", entityLogicalName, ex.Message);
                }

            // 2) Create entity (basic)
            try
                {
                var createEntityRequest = new CreateEntityRequest
                    {
                    Entity = new EntityMetadata
                        {
                        SchemaName = entitySchemaName,
                        LogicalName = entityLogicalName,
                        DisplayName = new Label("Process Log", 1033),
                        DisplayCollectionName = new Label("Process Logs", 1033),
                        OwnershipType = OwnershipTypes.UserOwned,
                        IsActivity = false,
                        },
                    PrimaryAttribute = new StringAttributeMetadata
                        {
                        SchemaName = primaryName,
                        LogicalName = primaryName,
                        DisplayName = new Label("Name", 1033),
                        RequiredLevel = new AttributeRequiredLevelManagedProperty(AttributeRequiredLevel.None),
                        MaxLength = 200
                        }
                    };

                await _dataverse.ExecuteAsync(createEntityRequest, cancellationToken);
                _logger.LogInformation("Created entity '{Entity}'.", entityLogicalName);
                }
            catch (Exception ex)
                {
                _logger.LogError(ex, "Failed creating entity {Entity}.", entityLogicalName);
                throw;
                }

            // 3) Add columns (attributes)
            async Task CreateAttributeIfMissingAsync(AttributeMetadata attribute)
                {
                try
                    {
                    var createAttrRequest = new CreateAttributeRequest
                        {
                        EntityName = entityLogicalName,
                        Attribute = attribute
                        };

                    await _dataverse.ExecuteAsync(createAttrRequest, cancellationToken);
                    _logger.LogInformation("Created attribute {0} on {1}.", attribute.SchemaName, entityLogicalName);
                    }
                catch (Exception ex)
                    {
                    // If already exists or another issue, log and continue
                    _logger.LogWarning(ex, "Could not create attribute {0} - maybe it already exists. {1}", attribute.SchemaName, ex.Message);
                    }
                }

            // define attributes to create
            var attrs = new AttributeMetadata[]
            {
        // integer: arp_totalrecords
        new IntegerAttributeMetadata
        {
            SchemaName = "arp_totalrecords",
            LogicalName = "arp_totalrecords",
            DisplayName = new Label("Total Records", 1033),
            RequiredLevel = new AttributeRequiredLevelManagedProperty(AttributeRequiredLevel.None)
        },

        // integer: arp_success
        new IntegerAttributeMetadata
        {
            SchemaName = "arp_success",
            LogicalName = "arp_success",
            DisplayName = new Label("Success Count", 1033)
        },

        // integer: arp_failed
        new IntegerAttributeMetadata
        {
            SchemaName = "arp_failed",
            LogicalName = "arp_failed",
            DisplayName = new Label("Failed Count", 1033)
        },

        // string: arp_status
        new StringAttributeMetadata
        {
            SchemaName = "arp_status",
            LogicalName = "arp_status",
            DisplayName = new Label("Status", 1033),
            MaxLength = 100
        },

        // string: arp_callbackurl
        new StringAttributeMetadata
        {
            SchemaName = "arp_callbackurl",
            LogicalName = "arp_callbackurl",
            DisplayName = new Label("Callback URL", 1033),
            MaxLength = 1000
        },

        // string: arp_notifyemail
        new StringAttributeMetadata
        {
            SchemaName = "arp_notifyemail",
            LogicalName = "arp_notifyemail",
            DisplayName = new Label("Notify Email", 1033),
            MaxLength = 200
        },

        // datetime: arp_starttime
        new DateTimeAttributeMetadata
        {
            SchemaName = "arp_starttime",
            LogicalName = "arp_starttime",
            DisplayName = new Label("Start Time", 1033),
            DateTimeBehavior = DateTimeBehavior.UserLocal
        },

        // datetime: arp_endtime
        new DateTimeAttributeMetadata
        {
            SchemaName = "arp_endtime",
            LogicalName = "arp_endtime",
            DisplayName = new Label("End Time", 1033),
            DateTimeBehavior = DateTimeBehavior.UserLocal
        },

        // memo: arp_errorjson
        new MemoAttributeMetadata
        {
            SchemaName = "arp_errorjson",
            LogicalName = "arp_errorjson",
            DisplayName = new Label("Error JSON", 1033),
            MaxLength = 1048576
        },

        // memo: arp_successjson
        new MemoAttributeMetadata
        {
            SchemaName = "arp_successjson",
            LogicalName = "arp_successjson",
            DisplayName = new Label("Success JSON", 1033),
            MaxLength = 1048576
        }
            };

            // create each attribute
            foreach (var a in attrs)
                {
                await CreateAttributeIfMissingAsync(a);
                }

            // 4) enable notes (annotation) relationship - the CreateEntityRequest above didn't set HasNotes,
            // but we can set relationship by UpdateEntityRequest to set HasNotes = true.
            try
                {
                var updateEntityReq = new UpdateEntityRequest
                    {
                    Entity = new EntityMetadata
                        {
                        SchemaName = entitySchemaName,
                        LogicalName = entityLogicalName,
                        HasActivities = false,
                        IsActivity = false,
                        // set HasNotes via LogicalName in UpdateEntityRequest
                        }
                    };

                await _dataverse.ExecuteAsync(updateEntityReq, cancellationToken);
                _logger.LogInformation("Updated entity metadata for {Entity}.", entityLogicalName);
                }
            catch (Exception ex)
                {
                _logger.LogWarning(ex, "Failed to update entity metadata for {Entity}: {Message}", entityLogicalName, ex.Message);
                }

            // 5) Publish customizations
            try
                {
                var pubReq = new PublishAllXmlRequest();
                await _dataverse.ExecuteAsync(pubReq, cancellationToken);
                _logger.LogInformation("Published customizations after creating {Entity}.", entityLogicalName);
                }
            catch (Exception ex)
                {
                _logger.LogWarning(ex, "Publish failed: {Message}", ex.Message);
                }
            }


        }
    }

using DocumentFormat.OpenXml.Spreadsheet;
using Microsoft.Azure.Functions.Worker;
using Microsoft.DurableTask;
using Microsoft.Extensions.Logging;
using Newtonsoft.Json;
using OtpDurableFunction.Domain.Exceptions;
using OtpDurableFunction.Domain.Models;
using OtpDurableFunction.Functions.Activities;
using OtpDurableFunction.Utilities;
using System.Linq;

namespace OtpDurableFunction.Functions.Orchestrators
    {
    public class OtpOrchestrator
        {
        [Function(nameof(OtpOrchestrator))]
        public async Task<OtpDataResponse> Run(
            [OrchestrationTrigger] TaskOrchestrationContext context)
            {
            ILogger logger = context.CreateReplaySafeLogger(nameof(OtpOrchestrator));

            try
                {
                var records = context.GetInput<List<Dictionary<string, object?>>>() ?? [];
                var processModel = new ProcessLogModel();

                //processModel.Name = "Otp Report";
                //processModel.StartTime = DateTime.Now;


                 processModel = await context.CallActivityAsync<ProcessLogModel>(nameof(ProcessLogActivity), processModel);

                logger.LogInformation($"OtpOrchestrator started with {records.Count} records.");

                var entityNames = LookupMappings.FieldToEntityMap.Values.Distinct().ToArray();

                var alternateKeysMetadata = await context.CallActivityAsync<Dictionary<string, string>>(
                    nameof(AlternateKeyMetadataActivity),
                    entityNames
                );

                logger.LogInformation("Retrieved alternate keys metadata.");

                var lookupTasks = new List<Task<Dictionary<string, Dictionary<string, Guid>>>>();
                foreach (var enityName in entityNames)
                    {
                    var lookupInput = new LookupActivityInput
                        {
                        EntityName = enityName,
                        LookupNames = [.. LookupMappings.EntityToFieldMap[enityName]],
                        AlternateKeyName = alternateKeysMetadata.GetValueOrDefault(enityName, string.Empty),
                        DataArray = records
                        };

                    lookupTasks.Add(context.CallActivityAsync<Dictionary<string, Dictionary<string, Guid>>>(
                   nameof(LookupMapperActivity),
                    lookupInput
                    ));
                    }

                var lookupResults = await Task.WhenAll(lookupTasks);

                var lookupMappingData = new Dictionary<string, Dictionary<string, Guid>>(StringComparer.OrdinalIgnoreCase);
                foreach (var lookup in lookupTasks)
                    {
                    var lookupData = await lookup;
                    if (lookupData != null && lookupData.Count != 0)
                        {
                        lookupMappingData.TryAdd(lookupData.Keys.First(), lookupData.Values.First());
                        }
                    }

                var lookupMappings = new LookupMappings()
                    {
                    AlternateKeys = alternateKeysMetadata,
                    Lookups = lookupMappingData
                    };

                var otpRecordProcessingTasks = new List<Task<OtpProcessingResult>>();

                foreach (var record in records)
                    {
                    var input = new EntityActivityInput
                        {
                        Record = record,
                        Lookup = lookupMappings
                        };

                    otpRecordProcessingTasks.Add(context.CallActivityAsync<OtpProcessingResult>(
                        nameof(ProcessOtpRecordActivity),
                        input
                    ));
                    }

                var results = new List<OtpProcessingResult>();

                foreach (var task in otpRecordProcessingTasks)
                    {
                    results.Add(await task);
                    }

                var success = results.Count(r => r.Success == 1);
                var failed = results.Count(r => r.Failed == 1);

                var successRecords = results
                                        .Where(r => r.Success == 1)
                                        .Select(r => r.Record)
                                        .ToList();

                var failedRecords = results
                                        .Where(r => r.Failed == 1)
                                        .Select(r => r.Record)
                                        .ToList();

                logger.LogInformation($"Orchestration complete. Success = {success}, Failed = {failed}");

                processModel.Success = success; processModel.Failed = failed;
                processModel.SuccessJson = JsonConvert.SerializeObject(successRecords, Formatting.Indented);
                processModel.ErrorJson = JsonConvert.SerializeObject(failedRecords, Formatting.Indented);
                processModel.CallbackUrl = context.InstanceId;
                processModel.Status = "Completed";
                processModel.EndTime = context.CurrentUtcDateTime;
                processModel =
                await context.CallActivityAsync<ProcessLogModel>(nameof(ProcessLogActivity), processModel);
                logger.LogInformation($"Process log updated with ID {processModel.LogId}.");

                return new OtpDataResponse
                    {
                    Success = success,
                    Failed = failed,
                    SuccessJson = successRecords,
                    ErroJson = failedRecords
                    };

                }
            catch (AlternateKeyMissingException)
                {
                throw;
                }
            catch (LookupResolutionException)
                {
                throw;
                }
            catch (Exception ex)
                {
                logger.LogError(ex, "An unexpected error occurred in OtpOrchestrator.");
                throw;
                }
            }
        }
    }

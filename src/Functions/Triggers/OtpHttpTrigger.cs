using Microsoft.Azure.Functions.Worker;
using Microsoft.Azure.Functions.Worker.Http;
using Microsoft.DurableTask.Client;
using Microsoft.Extensions.Logging;
using Microsoft.Xrm.Sdk;
using OtpDurableFunction.Application.Interfaces;
using OtpDurableFunction.Domain.Exceptions;
using OtpDurableFunction.Domain.Models;
using OtpDurableFunction.Functions.Orchestrators;
using OtpDurableFunction.Utilities;
using System.Text.Json;

namespace OtpDurableFunction.Functions.Triggers
    {
    public class OtpHttpTrigger
        {
        private readonly ILogger<OtpHttpTrigger> _logger;
        private readonly IInputProcessingService _inputProcessingService;

        public OtpHttpTrigger(ILogger<OtpHttpTrigger> logger,
                              IInputProcessingService inputProcessingService)
            {
            _logger = logger;
            _inputProcessingService = inputProcessingService;
            }

        [Function(nameof(OtpHttpTrigger))]
        public async Task<HttpResponseData> Run(
            [HttpTrigger(AuthorizationLevel.Anonymous, "post", Route = "otp/process")] HttpRequestData req,
            [DurableClient] DurableTaskClient client)
            {
            _logger.LogInformation("OTP process HTTP trigger invoked.");

            string rawBody = await new StreamReader(req.Body).ReadToEndAsync();
            if (string.IsNullOrWhiteSpace(rawBody))
                return await HttpResponseHelper.BuildError(req, "Request body cannot be empty.");

            try
                {
                //var jsonPayload = _inputProcessingService.NormalizeXmlOrJson(rawBody, req);

                var records = _inputProcessingService.Parse(rawBody).ToList();

                _inputProcessingService.ValidateRecords(records);

                var instanceId = await client.ScheduleNewOrchestrationInstanceAsync(
                    nameof(OtpOrchestrator),
                    records
                );

                //            _logger.LogInformation("Started orchestration {Id}", instanceId);

                //            Task<OrchestrationMetadata> responseData = client.WaitForInstanceCompletionAsync(
                //            instanceId,
                //            true
                //        );

                //            responseData.Wait();

                //            var output = JsonSerializer.Deserialize<OtpDataResponse>(
                //                responseData.Result.SerializedOutput ?? "{}",
                //                new JsonSerializerOptions
                //                    {
                //                    PropertyNameCaseInsensitive = true
                //                    }
                //);

                return await HttpResponseHelper.BuildSuccess(
                    req,
                    "OTP Report processing Started."
                );

                }
            catch (AlternateKeyMissingException ex)
                {
                _logger.LogError(ex, $"Alternate key not configured for entity '{ex.EntityName}'. ");

                return await HttpResponseHelper.BuildError(req, ex.Message, $"Alternate key not configured for entity '{ex.EntityName}'. ");
                }
            catch (LookupResolutionException ex)
                {
                _logger.LogError(ex, "Lookup failed for {Entity}", ex.EntityName);

                return await HttpResponseHelper.BuildError(req, ex.Message, $"Lookup failed for  ex.EntityName");
                }
            catch (OperationCanceledException)
                {
                _logger.LogWarning("Orchestration did not complete within the timeout period.");
                return await HttpResponseHelper.BuildSuccess(
                    req,
                    "Instance started",
                    "Orchestration started - processing continues asynchronously."
                    );
                }
            catch (Exception ex)
                {
                _logger.LogError(ex, "OTP processing failed.");
                return await HttpResponseHelper.BuildError(req, ex.Message, "Processing failed");
                }
            }
        }
    }

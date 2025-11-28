using Microsoft.Azure.Functions.Worker;
using Microsoft.Extensions.Logging;
using OtpDurableFunction.Application.Interfaces;
using OtpDurableFunction.Domain.Models;

namespace OtpDurableFunction.Functions.Activities
    {
    public class ProcessOtpRecordActivity
        {
        private readonly IProcessingService _processingService;
        private readonly ILogger<ProcessOtpRecordActivity> _logger;

        public ProcessOtpRecordActivity(IProcessingService processingService, ILogger<ProcessOtpRecordActivity> logger)
            {
            _processingService = processingService;
            _logger = logger;
            }

        [Function(nameof(ProcessOtpRecordActivity))]
        public async Task<OtpProcessingResult> Run([ActivityTrigger] EntityActivityInput input)
            {
            _logger.LogInformation("ProcessOtpRecordActivity invoked.");

            var result = await _processingService.ProcessRecordAsync(input.Record, input.Lookup);
            return result;

            }
        }
    }

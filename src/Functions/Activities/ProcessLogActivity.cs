using Microsoft.Azure.Functions.Worker;
using Microsoft.Extensions.Logging;
using Microsoft.Xrm.Sdk;
using OtpDurableFunction.Application.Interfaces;
using OtpDurableFunction.Domain.Models;
using OtpDurableFunction.Utilities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OtpDurableFunction.Functions.Activities
    {
    public class ProcessLogActivity
        {
        private readonly ILogProcessingService _logProcessingService;
        private readonly ILogger<ProcessLogActivity> _logger;

        public ProcessLogActivity(ILogProcessingService logProcessingService, ILogger<ProcessLogActivity> logger)
            {
            _logProcessingService = logProcessingService;
            _logger = logger;
            }

        [Function(nameof(ProcessLogActivity))]
        public async Task<ProcessLogModel> Run([ActivityTrigger] ProcessLogModel logModel)
            {
            if (logModel.LogId == Guid.Empty)
                {
                _logger.LogInformation("Creating new process log entity.");
                return await _logProcessingService.CreateLogEntityAsync(logModel);
                }
            else
                {
                _logger.LogInformation("Updating existing process log entity with ID {LogId}.", logModel.LogId);
                ProcessLogModel processLogModel = await _logProcessingService.UpdateLogEntityAsync(logModel);
                if (logModel.SuccessJson != null)
                    {

                    byte[] successFileContent = ExcelHelper.BuildExcelFromJson(JsonConverter.ParseStreaming(logModel.SuccessJson), logModel.Name + "_Success.xlsx");
                    await _logProcessingService.UploadFileToNotesAsync(processLogModel.LogId, processLogModel.Name + "_Success.xlsx", successFileContent);
                    }

                if (logModel.ErrorJson != null)
                    {

                    byte[] successFileContent = ExcelHelper.BuildExcelFromJson(JsonConverter.ParseStreaming(logModel.ErrorJson), logModel.Name + "_Error.xlsx");
                    await _logProcessingService.UploadFileToNotesAsync(processLogModel.LogId, processLogModel.Name + "_Error.xlsx", successFileContent);
                    }
                return processLogModel;
                }
            }
        }
    }

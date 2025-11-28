using OtpDurableFunction.Domain.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OtpDurableFunction.Application.Interfaces
    {
    public interface ILogProcessingService
        {
        public Task<ProcessLogModel> CreateLogEntityAsync(ProcessLogModel logModel);

        public Task<ProcessLogModel> UpdateLogEntityAsync(ProcessLogModel logModel);
        public Task<Guid> UploadFileToNotesAsync(Guid logId, string fileName, byte[] fileContent, string mimeType = "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet");

        }
    }

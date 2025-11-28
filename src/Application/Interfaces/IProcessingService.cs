using OtpDurableFunction.Domain.Models;

namespace OtpDurableFunction.Application.Interfaces
    {
    public interface IProcessingService
        {
        Task<OtpProcessingResult> ProcessRecordAsync(IReadOnlyDictionary<string, object?> record, LookupMappings lookup, CancellationToken cancellationToken = default);
        }
    }

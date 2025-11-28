using OtpDurableFunction.Domain.Models;

namespace OtpDurableFunction.Application.Interfaces
    {
    public interface ILookupService
        {

        Task<IDictionary<string, string>> GetAlternateKeysMetadataAsync(IEnumerable<string> entityNames, CancellationToken cancellationToken = default);

        Task<IDictionary<string, Guid>> ResolveOrCreateLookupsAsync(LookupActivityInput lookupInput, CancellationToken cancellationToken = default);

        }
    }

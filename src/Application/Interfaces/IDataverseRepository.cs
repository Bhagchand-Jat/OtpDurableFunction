
using Microsoft.Xrm.Sdk;

namespace OtpDurableFunction.Application.Interfaces
    {
    public interface IDataverseRepository : IDisposable
        {

        Task<OrganizationResponse> ExecuteAsync(OrganizationRequest request, CancellationToken cancellationToken = default);
        Task<string?> GetAlternateKeyNameAsync(string entityLogicalName, CancellationToken cancellationToken = default);

        Task<Dictionary<string, Guid>> ResolveOrCreateEntitiesAsync(string entityLogicalName, string alternateKeyAttribute, IEnumerable<string> alternateKeyValues, CancellationToken cancellationToken = default);

        Task<Guid> CreateEntityAsync(Entity entity, CancellationToken cancellationToken = default);
        Task UpdateEntityAsync(Entity entity, Guid entityId, CancellationToken cancellationToken = default);

        Task<Guid> UpsertEntityByAlternateKeyAsync(
            string entityLogicalName,
            string alternateKeyAttribute,
            object alternateKeyValue,
            Entity entity,
            CancellationToken cancellationToken = default);

        Task<Guid> UploadNoteFileAsync(Guid regardingObjectId, string regardingObjectType, string fileName, byte[] fileContent, string mimeType, CancellationToken cancellationToken = default);
        }
    }

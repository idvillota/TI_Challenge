namespace JobTracker.Modules.Jobs.Application.Abstractions;

public interface IContactDirectory
{
    Task<IReadOnlyDictionary<Guid, string>> GetNamesByIdsAsync(
        IReadOnlyCollection<Guid> contactIds,
        Guid organizationId,
        CancellationToken cancellationToken = default);
}

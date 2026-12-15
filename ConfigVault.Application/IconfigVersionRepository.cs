using ConfigVault.Domain;

namespace ConfigVault.Application;

public interface IConfigVersionRepository
{
    Task<ConfigVersion?> Get(Guid id, CancellationToken ct = default);
    Task<ConfigVersion?> GetCurrentActiveVersion(Guid id, CancellationToken ct = default);
    Task Add(ConfigVersion version, CancellationToken ct = default);
    Task SaveChanges(CancellationToken ct = default);
    Task<int?> GetBiggerVersionNumber(string key, CancellationToken ct = default);
    Task<bool> CheckIfVersionExistWithKey(string key, CancellationToken ct = default);
}
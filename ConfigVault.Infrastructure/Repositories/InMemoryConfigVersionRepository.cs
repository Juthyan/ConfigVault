
using ConfigVault.Application;
using ConfigVault.Domain;

namespace ConfigVault.Infrastructure.Repositories;

public class InMemoryConfigVersionRepository : IConfigVersionRepository
{
    private readonly List<ConfigVersion> _versions = [];

    public Task<ConfigVersion?> Get(
        Guid id,
        CancellationToken ct = default)
    {
        var version = _versions.SingleOrDefault(v => v.Id == id);
        return Task.FromResult(version);
    }

    public Task Add(
        ConfigVersion version,
        CancellationToken ct = default)
    {
        _versions.Add(version);
        return Task.CompletedTask;
    }

    public Task SaveChanges(CancellationToken ct = default)
    {
        return Task.CompletedTask;
    }

    public Task<int?> GetBiggerVersionNumber(
        string key,
        CancellationToken ct = default)
    {
        var versionNumber = _versions
            .Where(v => v.Key == key)
            .Select(v => (int?)v.VersionNumber)
            .Max();

        return Task.FromResult(versionNumber);
    }

    public Task<bool> CheckIfVersionExistWithKey(
        string key,
        CancellationToken ct = default)
    {
        var exists = _versions.Any(v =>
            v.Key == key &&
            (v.Status == ConfigStatus.Draft ||
             v.Status == ConfigStatus.Approved));

        return Task.FromResult(exists);
    }

    public Task<ConfigVersion?> GetCurrentActiveVersion(
    Guid id,
    CancellationToken ct = default)
    {
        ct.ThrowIfCancellationRequested();

        var version = _versions.SingleOrDefault(
            v => v.Id == id && v.Status == ConfigStatus.Active);

        return Task.FromResult(version);
    }
}

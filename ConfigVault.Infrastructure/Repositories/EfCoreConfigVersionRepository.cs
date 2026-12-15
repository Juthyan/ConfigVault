using ConfigVault.Application;
using ConfigVault.Domain;
using ConfigVault.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace ConfigVault.Infrastructure.Repositories;

public class EfCoreConfigVersionRepository : IConfigVersionRepository
{

    private readonly ConfigVaultDbContext _context;

    public EfCoreConfigVersionRepository(ConfigVaultDbContext context)
    {
        _context = context;
    }

    public async Task<ConfigVersion?> Get(Guid id, CancellationToken ct = default)
    {
        return await _context.ConfigVersions
            .SingleOrDefaultAsync(v => v.Id == id, ct);
    }

    public async Task<ConfigVersion?> GetCurrentActiveVersion(Guid id, CancellationToken ct = default)
    {
        return await _context.ConfigVersions
            .SingleOrDefaultAsync(
                v => v.Id == id && v.Status == ConfigStatus.Active,
                ct);
    }

    public async Task Add(ConfigVersion version, CancellationToken ct = default)
    {
        _context.ConfigVersions.Add(version);
        await _context.SaveChangesAsync(ct);
    }

    public async Task SaveChanges(CancellationToken ct = default)
    {
        await _context.SaveChangesAsync(ct);
    }

    public async Task<int?> GetBiggerVersionNumber(string key, CancellationToken ct)
    {
        return await _context.ConfigVersions
        .Where(v => v.Key == key)
        .Select(v => (int?)v.VersionNumber)
        .MaxAsync(ct);
    }

    public async Task<bool> CheckIfVersionExistWithKey(string key, CancellationToken ct)
    {
        return await _context.ConfigVersions
        .AnyAsync(v => v.Key == key, ct);
    }
}
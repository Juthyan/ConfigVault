using ConfigVault.Domain;
using Microsoft.Extensions.Logging;

namespace ConfigVault.Application;

public class ArchiveConfigurationCommandHandler(IConfigVersionRepository _repository, ILogger<ArchiveConfigurationCommandHandler> _logger, TimeProvider _provider)
{
    public async Task Handle(ArchiveConfigurationCommand command, CancellationToken ct)
    {   
        var config = await _repository.Get(command.Id, ct) ?? throw new DomainException("Configuration version not found.");
        config.Reject(_provider.GetUtcNow());
        await _repository.SaveChanges(ct);

        _logger.LogInformation(
            "Config version archived successfully"
        );
    }
}
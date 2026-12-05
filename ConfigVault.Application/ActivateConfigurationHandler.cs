using ConfigVault.Domain;
using Microsoft.Extensions.Logging;

namespace ConfigVault.Application;

public class ActivateConfigVersionHandler(IConfigVersionRepository _repository, ILogger<ActivateConfigVersionHandler> _logger, TimeProvider _provider)
{
    public async Task Handle(ActivateConfigVersionCommand command, CancellationToken ct = default)
    {
        _logger.LogInformation(
            "Handling ActivateConfigVersion for {ConfigVersionId}",
            command.ConfigVersionId
        );

        var version = await _repository.Get(command.ConfigVersionId, ct);

        if (version is null)
        {
            _logger.LogWarning(
               "Config version {ConfigVersionId} not found when trying to activate",
               command.ConfigVersionId
           );

            throw new DomainException($"Config version {command.ConfigVersionId} not found.");
        }

        version.Activate(_provider.GetUtcNow());
        await _repository.SaveChanges(ct);

        _logger.LogInformation(
            "Config version {ConfigVersionId} activated successfully",
            command.ConfigVersionId
        );
    }
}

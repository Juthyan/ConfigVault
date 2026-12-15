using System.Runtime.CompilerServices;
using ConfigVault.Domain;
using Microsoft.Extensions.Logging;

namespace ConfigVault.Application;

public class RejectConfigurationCommandHandler(IConfigVersionRepository _repository, ILogger<RejectConfigurationCommandHandler> _logger, TimeProvider _provider)
{
    public async Task Handle(RejectConfigurationCommand command, CancellationToken ct = default)
    {
        var config = await _repository.Get(command.Id, ct) ?? throw new DomainException("Configuration version not found.");
        config.Reject(_provider.GetUtcNow());
        await _repository.SaveChanges(ct);

        _logger.LogInformation(
            "Config version rejected successfully"
        );
    }
}
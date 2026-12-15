using ConfigVault.Application.Exceptions;
using Microsoft.Extensions.Logging;

namespace ConfigVault.Application;

public class ApproveConfigVersionHandler(IConfigVersionRepository _repository, ILogger<ApproveConfigVersionHandler> _logger, TimeProvider _provider)
{
    public async Task Handle(ApproveConfigVersionCommand command, CancellationToken ct = default)
    {
        _logger.LogInformation(
            "Handling ApproveConfigVersion for {ConfigVersionId}",
            command.ConfigVersionId
        );

        var version = await _repository.Get(command.ConfigVersionId, ct);

        if (version is null)
        {
            _logger.LogWarning(
               "Config version {ConfigVersionId} not found when trying to approve",
               command.ConfigVersionId
           );

            throw new NotFoundException($"Config version {command.ConfigVersionId} not found.");
        }

        version.Approve(_provider.GetUtcNow());
        await _repository.SaveChanges(ct);

        _logger.LogInformation(
            "Config version {ConfigVersionId} approved successfully",
            command.ConfigVersionId
        );
    }
}
using System.ComponentModel;
using System.Threading.Tasks;
using ConfigVault.Domain;
using Microsoft.Extensions.Logging;

namespace ConfigVault.Application;

public class CreateDraftConfigurationCommandHandler(IConfigVersionRepository _repository, ILogger<CreateDraftConfigurationCommandHandler> _logger, TimeProvider _provider)
{
    public async Task<ConfigVersion> Handle(CreateDraftConfigurationCommand command, CancellationToken ct = default)
    {
        _logger.LogInformation(
            "Create new config draft"
        );

        if (await _repository.CheckIfVersionExistWithKey(command.Key, ct))
        {
            throw new DomainException("Key already exist");
        }

        var versionNumber = (await _repository.GetBiggerVersionNumber(command.Key, ct) ?? 0) + 1;

        ConfigVersion config = ConfigVersion.CreateDraft(
            command.Key,
            command.Content,
            _provider.GetUtcNow(),
            versionNumber
        );

        await _repository.Add(config, ct);

        _logger.LogInformation(
            "New draft {Id} created",
            config.Id
        );

        return config;
    }
}

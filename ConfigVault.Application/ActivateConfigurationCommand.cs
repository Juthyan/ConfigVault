namespace ConfigVault.Application;

public record ActivateConfigVersionCommand(Guid ConfigVersionId, CancellationToken ct = default);

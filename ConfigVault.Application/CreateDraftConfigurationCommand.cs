namespace ConfigVault.Application;

public sealed record CreateDraftConfigurationCommand(string Key, string Content);
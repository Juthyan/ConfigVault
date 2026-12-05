
namespace ConfigVault.Application.Tests;

using ConfigVault.Domain;
using ConfigVault.Application;
using ConfigVault.Infrastructure.Repositories;
using Microsoft.Extensions.Logging.Abstractions;
using Microsoft.Extensions.Time.Testing;

public class CreateDraftConfigurationCommandHandlerTests
{
    private static readonly DateTimeOffset CreatedAt =
        new(2026, 1, 1, 12, 0, 0, TimeSpan.Zero);

    [Fact]
    public async Task Handle_Creates_And_Saves_ConfigVersion()
    {
        var repo = new InMemoryConfigVersionRepository();
        var timeProvider = new FakeTimeProvider(CreatedAt);
        var logger = NullLogger<CreateDraftConfigurationCommandHandler>.Instance;

        var handler = new CreateDraftConfigurationCommandHandler(
            repo,
            logger,
            timeProvider);

        var command = new CreateDraftConfigurationCommand(
            "sentinel.camera.health",
            """{"enabled": true}""");

        var result = await handler.Handle(command);

        var saved = await repo.Get(result.Id);

        Assert.NotNull(saved);
        Assert.Equal(result.Id, saved.Id);
        Assert.Equal("sentinel.camera.health", saved.Key);
        Assert.Equal(1, saved.VersionNumber);
        Assert.Equal(ConfigStatus.Draft, saved.Status);
        Assert.Equal(CreatedAt, saved.CreatedAt);
    }

    [Fact]
    public async Task Handle_Throws_When_Draft_Already_Exists_For_Key()
    {
        var repo = new InMemoryConfigVersionRepository();
        var timeProvider = new FakeTimeProvider(CreatedAt);
        var logger = NullLogger<CreateDraftConfigurationCommandHandler>.Instance;

        var existing = ConfigVersion.CreateDraft(
            "sentinel.camera.health",
            """{"enabled": true}""",
            CreatedAt,
            1);

        await repo.Add(existing);

        var handler = new CreateDraftConfigurationCommandHandler(
            repo,
            logger,
            timeProvider);

        var command = new CreateDraftConfigurationCommand(
            "sentinel.camera.health",
            """{"enabled": false}""");

        await Assert.ThrowsAsync<DomainException>(
            () => handler.Handle(command));
    }

    [Fact]
    public async Task Handle_Throws_When_Approved_Version_Already_Exists_For_Key()
    {
        var repo = new InMemoryConfigVersionRepository();
        var timeProvider = new FakeTimeProvider(CreatedAt.AddHours(2));
        var logger = NullLogger<CreateDraftConfigurationCommandHandler>.Instance;

        var existing = ConfigVersion.CreateDraft(
            "sentinel.camera.health",
            """{"enabled": true}""",
            CreatedAt,
            1);

        existing.Approve(CreatedAt.AddHours(1));

        await repo.Add(existing);

        var handler = new CreateDraftConfigurationCommandHandler(
            repo,
            logger,
            timeProvider);

        var command = new CreateDraftConfigurationCommand(
            "sentinel.camera.health",
            """{"enabled": false}""");

        await Assert.ThrowsAsync<DomainException>(
            () => handler.Handle(command));
    }
}

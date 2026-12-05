
namespace ConfigVault.Application.Tests;

using ConfigVault.Domain;
using ConfigVault.Application;
using Microsoft.Extensions.Logging.Abstractions;
using Microsoft.Extensions.Time.Testing;
using ConfigVault.Infrastructure.Repositories;

public class ActivateConfigVersionHandlerTests
{
    [Fact]
    public async Task Handle_Activates_And_Saves_ConfigVersion()
    {
        var repo = new InMemoryConfigVersionRepository();
        var logger = NullLogger<ActivateConfigVersionHandler>.Instance;

        var activatedAt = new DateTimeOffset(
            2026, 1, 1, 14, 0, 0, TimeSpan.Zero);

        var timeProvider = new FakeTimeProvider(activatedAt);

        var createdAt = activatedAt.AddHours(-2);

        var version = ConfigVersion.CreateDraft(
            "sentinel.camera.health",
            """{"enabled": true}""",
            createdAt,
            1);

        version.Approve(activatedAt.AddHours(-1));

        await repo.Add(version);

        var handler = new ActivateConfigVersionHandler(
            repo, logger, timeProvider);

        var command = new ActivateConfigVersionCommand(version.Id);

        await handler.Handle(command);

        var updated = await repo.Get(version.Id);

        Assert.NotNull(updated);
        Assert.Equal(ConfigStatus.Active, updated!.Status);
        Assert.Equal(activatedAt, updated.ActivatedAt);
    }

    [Fact]
    public async Task Handle_Throws_When_ConfigVersion_Not_Found()
    {
        var repo = new InMemoryConfigVersionRepository();
        var logger = NullLogger<ActivateConfigVersionHandler>.Instance;

        var timeProvider = new FakeTimeProvider(
            DateTimeOffset.UtcNow);

        var handler = new ActivateConfigVersionHandler(
            repo, logger, timeProvider);

        var command = new ActivateConfigVersionCommand(Guid.NewGuid());

        await Assert.ThrowsAsync<DomainException>(
            () => handler.Handle(command));
    }
}


namespace ConfigVault.Application.Tests;

using ConfigVault.Domain;
using ConfigVault.Application;
using ConfigVault.Infrastructure.Repositories;
using Microsoft.Extensions.Logging.Abstractions;
using Microsoft.Extensions.Time.Testing;

public class ApproveConfigVersionHandlerTests
{
    private static readonly DateTimeOffset CreatedAt =
        new(2026, 1, 1, 12, 0, 0, TimeSpan.Zero);

    private static readonly DateTimeOffset ApprovedAt =
        CreatedAt.AddHours(1);

    [Fact]
    public async Task Handle_Approves_And_Saves_ConfigVersion()
    {
        var repo = new InMemoryConfigVersionRepository();
        var timeProvider = new FakeTimeProvider(ApprovedAt);
        var logger = NullLogger<ApproveConfigVersionHandler>.Instance;

        var version = ConfigVersion.CreateDraft(
            "sentinel.camera.health",
            """{"enabled": true}""",
            CreatedAt,
            1);

        await repo.Add(version);

        var handler = new ApproveConfigVersionHandler(
            repo,
            logger,
            timeProvider);

        await handler.Handle(
            new ApproveConfigVersionCommand(version.Id));

        var updated = await repo.Get(version.Id);

        Assert.NotNull(updated);
        Assert.Equal(ConfigStatus.Approved, updated.Status);
        Assert.Equal(ApprovedAt, updated.ApprovedAt);
    }

    [Fact]
    public async Task Handle_Throws_When_ConfigVersion_Not_Found()
    {
        var repo = new InMemoryConfigVersionRepository();
        var timeProvider = new FakeTimeProvider(ApprovedAt);
        var logger = NullLogger<ApproveConfigVersionHandler>.Instance;

        var handler = new ApproveConfigVersionHandler(
            repo,
            logger,
            timeProvider);

        await Assert.ThrowsAsync<DomainException>(
            () => handler.Handle(
                new ApproveConfigVersionCommand(Guid.NewGuid())));
    }

    [Fact]
    public async Task Handle_Throws_When_ConfigVersion_Is_Not_Draft()
    {
        var repo = new InMemoryConfigVersionRepository();
        var timeProvider = new FakeTimeProvider(ApprovedAt);
        var logger = NullLogger<ApproveConfigVersionHandler>.Instance;

        var version = ConfigVersion.CreateDraft(
            "sentinel.camera.health",
            """{"enabled": true}""",
            CreatedAt,
            1);

        version.Approve(ApprovedAt.AddMinutes(-1));

        await repo.Add(version);

        var handler = new ApproveConfigVersionHandler(
            repo,
            logger,
            timeProvider);

        await Assert.ThrowsAsync<DomainException>(
            () => handler.Handle(
                new ApproveConfigVersionCommand(version.Id)));

        Assert.Equal(ConfigStatus.Approved, version.Status);
    }
}

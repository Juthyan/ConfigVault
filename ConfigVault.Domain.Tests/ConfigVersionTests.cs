
namespace ConfigVault.Domain.Tests;

public class ConfigVersionTests
{
    private static readonly DateTimeOffset CreatedAt =
        new(2026, 1, 1, 12, 0, 0, TimeSpan.Zero);

    private static readonly DateTimeOffset ApprovedAt =
        CreatedAt.AddHours(1);

    private static readonly DateTimeOffset ActivatedAt =
        ApprovedAt.AddHours(1);

    private static readonly DateTimeOffset ArchivedAt =
        ActivatedAt.AddHours(1);

    private static ConfigVersion CreateDraft() =>
        ConfigVersion.CreateDraft(
            "sentinel.camera.health",
            """{"enabled": true}""",
            CreatedAt,
            1);

    [Fact]
    public void New_configuration_starts_in_draft()
    {
        var setting = CreateDraft();

        Assert.Equal(ConfigStatus.Draft, setting.Status);
        Assert.Equal(1, setting.VersionNumber);
        Assert.Null(setting.ApprovedAt);
        Assert.Null(setting.ActivatedAt);
    }

    [Fact]
    public void Approved_configuration_can_be_activated()
    {
        var setting = CreateDraft();

        setting.Approve(ApprovedAt);
        setting.Activate(ActivatedAt);

        Assert.Equal(ConfigStatus.Active, setting.Status);
        Assert.Equal(ActivatedAt, setting.ActivatedAt);
    }

    [Fact]
    public void Active_configuration_can_be_archived()
    {
        var setting = CreateDraft();

        setting.Approve(ApprovedAt);
        setting.Activate(ActivatedAt);
        setting.Archive(ArchivedAt);

        Assert.Equal(ConfigStatus.Archived, setting.Status);
        Assert.Equal(ArchivedAt, setting.ArchivedAt);
    }

    [Fact]
    public void Cannot_activate_configuration_without_approval()
    {
        var setting = CreateDraft();

        Assert.Throws<DomainException>(
            () => setting.Activate(ActivatedAt));
    }

    [Fact]
    public void Cannot_archive_configuration_that_is_not_active()
    {
        var setting = CreateDraft();

        Assert.Throws<DomainException>(
            () => setting.Archive(ArchivedAt));
    }

    [Fact]
    public void Cannot_approve_configuration_that_is_not_draft()
    {
        var setting = CreateDraft();

        setting.Approve(ApprovedAt);

        Assert.Throws<DomainException>(
            () => setting.Approve(ApprovedAt));
    }

    [Fact]
    public void Cannot_approve_before_creation_date()
    {
        var setting = CreateDraft();

        Assert.Throws<DomainException>(
            () => setting.Approve(CreatedAt.AddMinutes(-1)));
    }

    [Fact]
    public void Cannot_activate_before_approval_date()
    {
        var setting = CreateDraft();

        setting.Approve(ApprovedAt);

        Assert.Throws<DomainException>(
            () => setting.Activate(CreatedAt));
    }

    [Fact]
    public void Cannot_archive_before_activation_date()
    {
        var setting = CreateDraft();

        setting.Approve(ApprovedAt);
        setting.Activate(ActivatedAt);

        Assert.Throws<DomainException>(
            () => setting.Archive(ApprovedAt));
    }
}

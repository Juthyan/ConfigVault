using System.Text;
using System.Text.Json;
using System.Text.RegularExpressions;

namespace ConfigVault.Domain;

public class ConfigVersion
{
    public const int MaxKeyLength = 100;
    public const int MaxContentBytes = 64 * 1024;
    public Guid Id { get; private init; }
    public string Key { get; private set; } = null!;
    public int VersionNumber { get; private set; }
    public string Content { get; private set; } = null!;
    public ConfigStatus Status { get; private set; } = ConfigStatus.Draft;

    public DateTimeOffset CreatedAt { get; private set; }
    public DateTimeOffset? ApprovedAt { get; private set; }
    public DateTimeOffset? ActivatedAt { get; private set; }
    public DateTimeOffset? ArchivedAt { get; private set; }
    public DateTimeOffset? RejectedAt { get; private set; }

    private ConfigVersion() { }

    public void Approve(DateTimeOffset at)
    {
        if (Status != ConfigStatus.Draft)
            throw new DomainException("Only a Draft version can be approved.");

        if (at < CreatedAt)
            throw new DomainException("Approval date cannot be earlier than the creation date.");

        Status = ConfigStatus.Approved;
        ApprovedAt = at;
    }

    public void Activate(DateTimeOffset at)
    {
        if (Status != ConfigStatus.Approved)
            throw new DomainException("A configuration must be approved before activation.");

        if (at < ApprovedAt)
            throw new DomainException("Activation date cannot be earlier than the approval date.");

        Status = ConfigStatus.Active;
        ActivatedAt = at;
    }

    public void Archive(DateTimeOffset at)
    {
        if (Status != ConfigStatus.Active)
            throw new DomainException("Only active configurations can be archived.");

        if (at < ActivatedAt)
            throw new DomainException("Archive date cannot be earlier than the activation date.");

        Status = ConfigStatus.Archived;
        ArchivedAt = at;
    }

    public void Reject(DateTimeOffset at)
    {
        if (Status != ConfigStatus.Draft && Status != ConfigStatus.Approved)
            throw new DomainException("Only Draft or Approved configurations can be rejected.");

        if (at < (Status == ConfigStatus.Draft ? CreatedAt : ApprovedAt))
            throw new DomainException("Rejection date cannot be earlier than the previous transition.");

        Status = ConfigStatus.Rejected;
        RejectedAt = at;
    }

    public static ConfigVersion CreateDraft(
        string key, string content, DateTimeOffset createdAt, int versionNumber = 0)
    {
        ValidateKey(key);
        ValidateContent(content);
        ValidateVersionNumber(versionNumber);

        return new ConfigVersion
        {
            Id = Guid.NewGuid(),
            Key = key,
            Content = content,
            Status = ConfigStatus.Draft,
            CreatedAt = createdAt,
            VersionNumber = versionNumber
        };
    }

    private static readonly Regex KeyFormat =
        new(@"^[a-z0-9]+([.-][a-z0-9]+)*\z", RegexOptions.Compiled);
    private static void ValidateKey(string key)
    {
        if (string.IsNullOrWhiteSpace(key))
            throw new DomainException("Key is required.");

        if (key.Length > MaxKeyLength)
            throw new DomainException(
                $"Key is {key.Length} characters long; the limit is {MaxKeyLength}.");

        if (!KeyFormat.IsMatch(key))
            throw new DomainException(
                $"Key '{key}' is invalid. Expected format: lowercase letters, digits, " +
                "dots and hyphens, with no leading, trailing or consecutive separators " +
                "(example: genetec.health).");
    }
    private static void ValidateVersionNumber(int versionNumber)
    {

        if (versionNumber < 1)
        {
            throw new DomainException("Version Number incorrect");
        }
    }
    private static void ValidateContent(string content)
    {
        if (string.IsNullOrWhiteSpace(content))
            throw new DomainException("Content is required.");

        var byteCount = Encoding.UTF8.GetByteCount(content);
        if (byteCount > MaxContentBytes)
            throw new DomainException(
                $"Content is {byteCount} bytes; the limit is {MaxContentBytes}.");

        JsonDocument document;
        try
        {
            document = JsonDocument.Parse(content);
        }
        catch (JsonException)
        {
            throw new DomainException("Content is not valid JSON.");
        }

        using (document)
        {
            if (document.RootElement.ValueKind != JsonValueKind.Object)
                throw new DomainException(
                    "Content must be a JSON object (enclosed in braces).");

            if (!document.RootElement.EnumerateObject().Any())
                throw new DomainException(
                    "Content cannot be an empty object.");
        }
    }
}
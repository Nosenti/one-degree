using OneDegree.Domain.Common;

namespace OneDegree.Domain.Profiles;

/// <summary>
/// A person on One-Degree. Interests power intro suggestions, so they are normalised here:
/// trimmed, de-duplicated case-insensitively, and capped in number and length.
/// </summary>
public sealed class Profile : Entity<ProfileId>
{
    public const int DisplayNameMaxLength = 60;
    public const int TaglineMaxLength = 120;
    public const int InterestMaxLength = 40;
    public const int MaxInterests = 20;

    private readonly List<string> _interests = [];

    private Profile(ProfileId id, string displayName, string? tagline, DateTimeOffset createdAt)
        : base(id)
    {
        DisplayName = displayName;
        Tagline = tagline;
        CreatedAt = createdAt;
    }

    public string DisplayName { get; private set; }

    public string? Tagline { get; private set; }

    public IReadOnlyList<string> Interests => _interests.AsReadOnly();

    public DateTimeOffset CreatedAt { get; private init; }

    public static Result<Profile> Create(
        string displayName,
        string? tagline,
        IEnumerable<string> interests,
        DateTimeOffset now)
    {
        var name = displayName?.Trim() ?? string.Empty;
        if (name.Length == 0)
        {
            return ProfileErrors.DisplayNameRequired;
        }

        if (name.Length > DisplayNameMaxLength)
        {
            return ProfileErrors.DisplayNameTooLong;
        }

        var trimmedTagline = string.IsNullOrWhiteSpace(tagline) ? null : tagline.Trim();
        if (trimmedTagline?.Length > TaglineMaxLength)
        {
            return ProfileErrors.TaglineTooLong;
        }

        var profile = new Profile(ProfileId.New(), name, trimmedTagline, now);
        var result = profile.ReplaceInterests(interests);
        return result.IsSuccess ? Result.Success(profile) : result.Error;
    }

    public Result ReplaceInterests(IEnumerable<string> interests)
    {
        ArgumentNullException.ThrowIfNull(interests);

        var normalised = interests
            .Where(i => !string.IsNullOrWhiteSpace(i))
            .Select(i => i.Trim())
            .DistinctBy(i => i.ToUpperInvariant())
            .ToList();

        if (normalised.Count > MaxInterests)
        {
            return Result.Failure(ProfileErrors.TooManyInterests);
        }

        if (normalised.Any(i => i.Length > InterestMaxLength))
        {
            return Result.Failure(ProfileErrors.InterestTooLong);
        }

        _interests.Clear();
        _interests.AddRange(normalised);
        return Result.Success();
    }
}

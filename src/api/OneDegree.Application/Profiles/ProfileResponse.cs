using OneDegree.Domain.Profiles;

namespace OneDegree.Application.Profiles;

/// <summary>What the API returns. Never return domain entities directly.</summary>
public sealed record ProfileResponse(
    Guid Id,
    string DisplayName,
    string? Tagline,
    IReadOnlyList<string> Interests,
    DateTimeOffset CreatedAt)
{
    public static ProfileResponse From(Profile profile)
    {
        ArgumentNullException.ThrowIfNull(profile);
        return new(profile.Id.Value, profile.DisplayName, profile.Tagline, profile.Interests, profile.CreatedAt);
    }
}

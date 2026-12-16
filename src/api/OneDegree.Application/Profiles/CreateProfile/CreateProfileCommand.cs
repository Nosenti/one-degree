using OneDegree.Application.Abstractions;

namespace OneDegree.Application.Profiles.CreateProfile;

public sealed record CreateProfileCommand(string DisplayName, string? Tagline, IReadOnlyList<string> Interests)
    : ICommand<ProfileResponse>;

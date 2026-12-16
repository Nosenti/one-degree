using OneDegree.Domain.Common;

namespace OneDegree.Domain.Profiles;

public static class ProfileErrors
{
    public static Error DisplayNameRequired => Error.Validation(
        "Profile.DisplayNameRequired", "Display name is required.");

    public static Error DisplayNameTooLong => Error.Validation(
        "Profile.DisplayNameTooLong", $"Display name must be at most {Profile.DisplayNameMaxLength} characters.");

    public static Error TaglineTooLong => Error.Validation(
        "Profile.TaglineTooLong", $"Tagline must be at most {Profile.TaglineMaxLength} characters.");

    public static Error TooManyInterests => Error.Validation(
        "Profile.TooManyInterests", $"A profile can have at most {Profile.MaxInterests} interests.");

    public static Error InterestTooLong => Error.Validation(
        "Profile.InterestTooLong", $"Each interest must be at most {Profile.InterestMaxLength} characters.");

    public static Error NotFound(ProfileId id) => Error.NotFound(
        "Profile.NotFound", $"Profile '{id}' was not found.");
}

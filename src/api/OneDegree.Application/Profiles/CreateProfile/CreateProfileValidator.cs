using FluentValidation;

namespace OneDegree.Application.Profiles.CreateProfile;

/// <summary>
/// Validates the shape of the request (required fields, sizes) before any work is done.
/// Business rules live in the Domain; this only stops obviously bad input early.
/// </summary>
internal sealed class CreateProfileValidator : AbstractValidator<CreateProfileCommand>
{
    public CreateProfileValidator()
    {
        RuleFor(c => c.DisplayName).NotEmpty();
        RuleFor(c => c.Interests).NotNull();
    }
}

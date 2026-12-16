using FluentValidation;
using OneDegree.Application.Abstractions;
using OneDegree.Domain.Common;
using OneDegree.Domain.Profiles;

namespace OneDegree.Application.Profiles.CreateProfile;

internal sealed class CreateProfileHandler(
    IValidator<CreateProfileCommand> validator,
    IProfileRepository profiles,
    IUnitOfWork unitOfWork,
    TimeProvider clock)
    : ICommandHandler<CreateProfileCommand, ProfileResponse>
{
    public async Task<Result<ProfileResponse>> Handle(CreateProfileCommand command, CancellationToken cancellationToken)
    {
        var validation = await validator.ValidateAsync(command, cancellationToken);
        if (!validation.IsValid)
        {
            var first = validation.Errors[0];
            return Error.Validation($"CreateProfile.{first.PropertyName}", first.ErrorMessage);
        }

        var created = Profile.Create(command.DisplayName, command.Tagline, command.Interests, clock.GetUtcNow());
        if (created.IsFailure)
        {
            return created.Error;
        }

        profiles.Add(created.Value);
        await unitOfWork.SaveChangesAsync(cancellationToken);

        return ProfileResponse.From(created.Value);
    }
}

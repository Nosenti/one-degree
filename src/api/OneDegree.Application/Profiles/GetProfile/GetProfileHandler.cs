using OneDegree.Application.Abstractions;
using OneDegree.Domain.Common;
using OneDegree.Domain.Profiles;

namespace OneDegree.Application.Profiles.GetProfile;

internal sealed class GetProfileHandler(IProfileRepository profiles)
    : IQueryHandler<GetProfileQuery, ProfileResponse>
{
    public async Task<Result<ProfileResponse>> Handle(GetProfileQuery query, CancellationToken cancellationToken)
    {
        var id = new ProfileId(query.ProfileId);
        var profile = await profiles.GetByIdAsync(id, cancellationToken);

        return profile is null
            ? ProfileErrors.NotFound(id)
            : ProfileResponse.From(profile);
    }
}

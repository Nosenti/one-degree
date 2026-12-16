using OneDegree.Application.Abstractions;

namespace OneDegree.Application.Profiles.GetProfile;

public sealed record GetProfileQuery(Guid ProfileId) : IQuery<ProfileResponse>;

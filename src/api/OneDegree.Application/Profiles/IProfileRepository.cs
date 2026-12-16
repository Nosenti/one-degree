using OneDegree.Domain.Profiles;

namespace OneDegree.Application.Profiles;

public interface IProfileRepository
{
    Task<Profile?> GetByIdAsync(ProfileId id, CancellationToken cancellationToken);

    void Add(Profile profile);
}

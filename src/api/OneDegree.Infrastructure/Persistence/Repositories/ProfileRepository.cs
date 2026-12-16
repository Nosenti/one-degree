using Microsoft.EntityFrameworkCore;
using OneDegree.Application.Profiles;
using OneDegree.Domain.Profiles;

namespace OneDegree.Infrastructure.Persistence.Repositories;

internal sealed class ProfileRepository(OneDegreeDbContext db) : IProfileRepository
{
    public Task<Profile?> GetByIdAsync(ProfileId id, CancellationToken cancellationToken) =>
        db.Profiles.FirstOrDefaultAsync(p => p.Id == id, cancellationToken);

    public void Add(Profile profile) => db.Profiles.Add(profile);
}

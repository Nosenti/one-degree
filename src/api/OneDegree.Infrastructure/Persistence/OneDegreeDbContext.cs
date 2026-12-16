using Microsoft.EntityFrameworkCore;
using OneDegree.Application.Abstractions;
using OneDegree.Domain.Profiles;

namespace OneDegree.Infrastructure.Persistence;

public sealed class OneDegreeDbContext(DbContextOptions<OneDegreeDbContext> options)
    : DbContext(options), IUnitOfWork
{
    public DbSet<Profile> Profiles => Set<Profile>();

    async Task IUnitOfWork.SaveChangesAsync(CancellationToken cancellationToken) =>
        await SaveChangesAsync(cancellationToken);

    protected override void OnModelCreating(ModelBuilder modelBuilder) =>
        modelBuilder.ApplyConfigurationsFromAssembly(typeof(OneDegreeDbContext).Assembly);
}

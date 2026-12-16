namespace OneDegree.Application.Abstractions;

/// <summary>Commits everything a handler changed in one transaction.</summary>
public interface IUnitOfWork
{
    Task SaveChangesAsync(CancellationToken cancellationToken);
}

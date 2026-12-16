namespace OneDegree.Domain.Common;

/// <summary>
/// Base type for entities. Every entity has a strongly typed id.
/// </summary>
public abstract class Entity<TId>
    where TId : struct
{
    protected Entity(TId id) => Id = id;

    public TId Id { get; private init; }
}

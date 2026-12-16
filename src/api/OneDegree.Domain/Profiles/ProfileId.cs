namespace OneDegree.Domain.Profiles;

/// <summary>Strongly typed id, so a ProfileId can never be passed where an IntroductionId is expected.</summary>
public readonly record struct ProfileId(Guid Value)
{
    public static ProfileId New() => new(Guid.CreateVersion7());

    public override string ToString() => Value.ToString();
}

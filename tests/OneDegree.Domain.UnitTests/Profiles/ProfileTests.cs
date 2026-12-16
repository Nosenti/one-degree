using OneDegree.Domain.Profiles;

namespace OneDegree.Domain.UnitTests.Profiles;

public sealed class ProfileTests
{
    private static readonly DateTimeOffset Now = new(2026, 12, 16, 8, 0, 0, TimeSpan.Zero);

    [Fact]
    public void Create_trims_name_and_tagline()
    {
        var result = Profile.Create("  Maya Okonkwo ", "  Ceramicist ", [], Now);

        result.IsSuccess.ShouldBeTrue();
        result.Value.DisplayName.ShouldBe("Maya Okonkwo");
        result.Value.Tagline.ShouldBe("Ceramicist");
        result.Value.CreatedAt.ShouldBe(Now);
    }

    [Theory]
    [InlineData("")]
    [InlineData("   ")]
    public void Create_rejects_blank_display_name(string name)
    {
        var result = Profile.Create(name, null, [], Now);

        result.IsFailure.ShouldBeTrue();
        result.Error.ShouldBe(ProfileErrors.DisplayNameRequired);
    }

    [Fact]
    public void Create_rejects_display_name_over_max_length()
    {
        var result = Profile.Create(new string('a', Profile.DisplayNameMaxLength + 1), null, [], Now);

        result.Error.ShouldBe(ProfileErrors.DisplayNameTooLong);
    }

    [Fact]
    public void Interests_are_trimmed_and_deduplicated_ignoring_case()
    {
        var result = Profile.Create("Maya", null, ["Pottery", " pottery ", "Espresso", "  "], Now);

        result.Value.Interests.ShouldBe(["Pottery", "Espresso"]);
    }

    [Fact]
    public void Create_rejects_more_than_max_interests()
    {
        var interests = Enumerable.Range(0, Profile.MaxInterests + 1).Select(i => $"interest {i}");

        var result = Profile.Create("Maya", null, interests, Now);

        result.Error.ShouldBe(ProfileErrors.TooManyInterests);
    }
}

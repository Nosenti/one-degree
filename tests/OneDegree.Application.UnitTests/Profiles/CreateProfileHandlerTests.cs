using Microsoft.Extensions.Time.Testing;
using NSubstitute;
using OneDegree.Application.Abstractions;
using OneDegree.Application.Profiles;
using OneDegree.Application.Profiles.CreateProfile;
using OneDegree.Domain.Common;
using OneDegree.Domain.Profiles;

namespace OneDegree.Application.UnitTests.Profiles;

public sealed class CreateProfileHandlerTests
{
    private readonly IProfileRepository _profiles = Substitute.For<IProfileRepository>();
    private readonly IUnitOfWork _unitOfWork = Substitute.For<IUnitOfWork>();
    private readonly FakeTimeProvider _clock = new(new DateTimeOffset(2026, 12, 16, 8, 0, 0, TimeSpan.Zero));

    private CreateProfileHandler CreateHandler() => new(new CreateProfileValidator(), _profiles, _unitOfWork, _clock);

    [Fact]
    public async Task Valid_command_adds_profile_and_saves_once()
    {
        var command = new CreateProfileCommand("Maya", "Ceramicist", ["pottery"]);

        var result = await CreateHandler().Handle(command, TestContext.Current.CancellationToken);

        result.IsSuccess.ShouldBeTrue();
        result.Value.CreatedAt.ShouldBe(_clock.GetUtcNow());
        _profiles.Received(1).Add(Arg.Is<Profile>(p => p.DisplayName == "Maya"));
        await _unitOfWork.Received(1).SaveChangesAsync(Arg.Any<CancellationToken>());
    }

    [Fact]
    public async Task Invalid_command_returns_validation_error_and_saves_nothing()
    {
        var command = new CreateProfileCommand("", null, []);

        var result = await CreateHandler().Handle(command, TestContext.Current.CancellationToken);

        result.Error.Type.ShouldBe(ErrorType.Validation);
        _profiles.DidNotReceiveWithAnyArgs().Add(default!);
        await _unitOfWork.DidNotReceiveWithAnyArgs().SaveChangesAsync(TestContext.Current.CancellationToken);
    }
}

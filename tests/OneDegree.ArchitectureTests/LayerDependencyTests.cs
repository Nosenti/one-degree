using NetArchTest.Rules;

namespace OneDegree.ArchitectureTests;

/// <summary>
/// The dependency rule of Clean Architecture, enforced by the build:
/// Domain &lt;- Application &lt;- Infrastructure &lt;- Api. Arrows only point inwards.
/// </summary>
public sealed class LayerDependencyTests
{
    private const string Domain = "OneDegree.Domain";
    private const string Application = "OneDegree.Application";
    private const string Infrastructure = "OneDegree.Infrastructure";
    private const string Api = "OneDegree.Api";

    [Fact]
    public void Domain_depends_on_nothing_else_in_the_solution()
    {
        var result = Types.InAssembly(typeof(Domain.Common.Result).Assembly)
            .ShouldNot().HaveDependencyOnAny(Application, Infrastructure, Api)
            .GetResult();

        result.IsSuccessful.ShouldBeTrue(Describe(result));
    }

    [Fact]
    public void Application_does_not_depend_on_infrastructure_or_api()
    {
        var result = Types.InAssembly(typeof(Application.DependencyInjection).Assembly)
            .ShouldNot().HaveDependencyOnAny(Infrastructure, Api, "Microsoft.EntityFrameworkCore")
            .GetResult();

        result.IsSuccessful.ShouldBeTrue(Describe(result));
    }

    [Fact]
    public void Infrastructure_does_not_depend_on_api()
    {
        var result = Types.InAssembly(typeof(Infrastructure.DependencyInjection).Assembly)
            .ShouldNot().HaveDependencyOn(Api)
            .GetResult();

        result.IsSuccessful.ShouldBeTrue(Describe(result));
    }

    [Fact]
    public void Handlers_are_internal_and_sealed()
    {
        var result = Types.InAssembly(typeof(Application.DependencyInjection).Assembly)
            .That().HaveNameEndingWith("Handler")
            .Should().NotBePublic().And().BeSealed()
            .GetResult();

        result.IsSuccessful.ShouldBeTrue(Describe(result));
    }

    private static string Describe(NetArchTest.Rules.TestResult result) =>
        "Offending types: " + string.Join(", ", result.FailingTypeNames ?? []);
}

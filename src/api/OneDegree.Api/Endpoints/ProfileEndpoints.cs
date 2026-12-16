using OneDegree.Api.Infrastructure;
using OneDegree.Application.Abstractions;
using OneDegree.Application.Profiles;
using OneDegree.Application.Profiles.CreateProfile;
using OneDegree.Application.Profiles.GetProfile;

namespace OneDegree.Api.Endpoints;

internal static class ProfileEndpoints
{
    public static IEndpointRouteBuilder MapProfileEndpoints(this IEndpointRouteBuilder app)
    {
        var group = app.MapGroup("/api/profiles").WithTags("Profiles");

        // Phase 1 replaces this with "create my profile on first sign-in" once auth exists.
        group.MapPost("/", async (
                CreateProfileCommand command,
                ICommandHandler<CreateProfileCommand, ProfileResponse> handler,
                CancellationToken ct) =>
            {
                var result = await handler.Handle(command, ct);
                return result.IsSuccess
                    ? Results.Created($"/api/profiles/{result.Value.Id}", result.Value)
                    : result.ToProblem();
            })
            .WithName("CreateProfile")
            .Produces<ProfileResponse>(StatusCodes.Status201Created)
            .ProducesProblem(StatusCodes.Status400BadRequest);

        group.MapGet("/{id:guid}", async (
                Guid id,
                IQueryHandler<GetProfileQuery, ProfileResponse> handler,
                CancellationToken ct) =>
            {
                var result = await handler.Handle(new GetProfileQuery(id), ct);
                return result.IsSuccess ? Results.Ok(result.Value) : result.ToProblem();
            })
            .WithName("GetProfile")
            .Produces<ProfileResponse>()
            .ProducesProblem(StatusCodes.Status404NotFound);

        return app;
    }
}

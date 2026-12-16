using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using OneDegree.Application.Abstractions;
using OneDegree.Application.Profiles;
using OneDegree.Infrastructure.Persistence;
using OneDegree.Infrastructure.Persistence.Repositories;

namespace OneDegree.Infrastructure;

public static class DependencyInjection
{
    public static IServiceCollection AddInfrastructure(this IServiceCollection services, IConfiguration configuration)
    {
        var connectionString = configuration.GetConnectionString("Postgres")
            ?? throw new InvalidOperationException("Connection string 'Postgres' is not configured.");

        services.AddDbContext<OneDegreeDbContext>(options => options
            .UseNpgsql(connectionString, npgsql => npgsql.MigrationsHistoryTable("__ef_migrations_history", "public"))
            .UseSnakeCaseNamingConvention());

        services.AddScoped<IUnitOfWork>(sp => sp.GetRequiredService<OneDegreeDbContext>());
        services.AddScoped<IProfileRepository, ProfileRepository>();

        services.AddHealthChecks()
            .AddDbContextCheck<OneDegreeDbContext>("postgres", tags: ["ready"]);

        return services;
    }
}

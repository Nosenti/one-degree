using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using OneDegree.Domain.Profiles;

namespace OneDegree.Infrastructure.Persistence.Configurations;

internal sealed class ProfileConfiguration : IEntityTypeConfiguration<Profile>
{
    public void Configure(EntityTypeBuilder<Profile> builder)
    {
        // One schema per module keeps module boundaries visible in the database too.
        builder.ToTable("profiles", "profiles");

        builder.HasKey(p => p.Id);
        builder.Property(p => p.Id)
            .HasConversion(id => id.Value, value => new ProfileId(value))
            .ValueGeneratedNever();

        builder.Property(p => p.DisplayName).HasMaxLength(Profile.DisplayNameMaxLength).IsRequired();
        builder.Property(p => p.Tagline).HasMaxLength(Profile.TaglineMaxLength);
        builder.Property(p => p.CreatedAt).IsRequired();

        // Stored as a PostgreSQL text[] column, read through the private backing field.
        builder.PrimitiveCollection(p => p.Interests)
            .HasField("_interests")
            .UsePropertyAccessMode(PropertyAccessMode.Field)
            .IsRequired();
    }
}

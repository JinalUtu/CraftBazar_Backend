using CraftBazar.Infrastructure.Enums;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace CraftBazar.Infrastructure.Configurations;

public class RoleConfiguration : IEntityTypeConfiguration<Role>
{
    public void Configure(EntityTypeBuilder<Role> builder)
    {
        builder.ToTable("Roles");

        builder.HasKey(r => r.Id);

        builder.Property(r => r.Name)
            .IsRequired()
            .HasMaxLength(50);

        builder.HasIndex(r => r.Name)
            .IsUnique();

        // For static date, if we are using DateTime.UtcNow, it will cause issues with seeding as the value will change every time we run the application. So we will use a fixed date for seeding.
        var seedDate = new DateTime(
            2026, 12, 16, 0, 0, 0, DateTimeKind.Utc);

        builder.HasData(
            new Role
            {
                Id = (int)RoleType.Admin,
                Name = nameof(RoleType.Admin),
                CreatedDate = seedDate,
                IsDeleted = false
            },
            new Role
            {
                Id = (int)RoleType.Customer,
                Name = nameof(RoleType.Customer),
                CreatedDate = seedDate,
                IsDeleted = false
            },
            new Role
            {
                Id = (int)RoleType.Seller,
                Name = nameof(RoleType.Seller),
                CreatedDate = seedDate,
                IsDeleted = false
            },
            new Role
            {
                Id = (int)RoleType.Dispatcher,
                Name = nameof(RoleType.Dispatcher),
                CreatedDate = seedDate,
                IsDeleted = false
            }
        );
    }
}
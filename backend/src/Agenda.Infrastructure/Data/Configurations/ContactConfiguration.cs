using Agenda.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Agenda.Infrastructure.Data.Configurations;

public class ContactConfiguration : IEntityTypeConfiguration<Contact>
{
    public void Configure(EntityTypeBuilder<Contact> builder)
    {
        builder.ToTable("contacts");

        builder.HasKey(c => c.Id);

        builder.Property(c => c.Id)
            .HasColumnName("id")
            .ValueGeneratedNever();

        builder.Property(c => c.Name)
            .HasColumnName("name")
            .HasMaxLength(150)
            .IsRequired();

        builder.Property(c => c.LastName)
            .HasColumnName("last_name")
            .HasMaxLength(150);

        builder.Property(c => c.Email)
            .HasColumnName("email")
            .HasMaxLength(254);

        builder.Property(c => c.Phone)
            .HasColumnName("phone")
            .HasMaxLength(25)
            .IsRequired();

        builder.Property(c => c.CreatedAt)
            .HasColumnName("created_at")
            .IsRequired();

        builder.Property(c => c.UpdatedAt)
            .HasColumnName("updated_at");

        builder.Property(c => c.IsActive)
            .HasColumnName("is_active")
            .IsRequired()
            .HasDefaultValue(true);

        // Unique index on (name, last_name) so two people with same first name but different last name are allowed
        builder.HasIndex(c => new { c.Name, c.LastName }).IsUnique().HasFilter("`is_active` = 1");
        builder.HasIndex(c => c.Email).IsUnique().HasFilter("`is_active` = 1 AND `email` IS NOT NULL");
        builder.HasIndex(c => c.Phone).IsUnique().HasFilter("`is_active` = 1");

        builder.HasQueryFilter(c => c.IsActive);
    }
}

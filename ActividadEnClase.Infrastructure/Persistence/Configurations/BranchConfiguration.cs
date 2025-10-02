using ActividadEnClase.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace ActividadEnClase.Infrastructure.Persistence.Configurations;

public class BranchConfiguration : IEntityTypeConfiguration<Branch>
{
    public void Configure(EntityTypeBuilder<Branch> builder)
    {
        builder.HasKey(b => b.Id);
        
        builder.Property(b => b.NumberComercial)
            .IsRequired()
            .HasMaxLength(50);

        builder.Property(b => b.Address)
            .IsRequired()
            .HasMaxLength(500);

        builder.Property(b => b.Email)
            .IsRequired()
            .HasMaxLength(100);

        builder.Property(b => b.ContactName)
            .IsRequired()
            .HasMaxLength(200);

        builder.Property(b => b.Phone)
            .IsRequired()
            .HasMaxLength(20);

        builder.Property(b => b.CityId)
            .IsRequired();

        builder.Property(b => b.CompanyId)
            .IsRequired();

        builder.HasOne(b => b.City)
            .WithMany(c => c.Branches)
            .HasForeignKey(b => b.CityId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne(b => b.Company)
            .WithMany(c => c.Branches)
            .HasForeignKey(b => b.CompanyId)
            .OnDelete(DeleteBehavior.Cascade);
    }
}

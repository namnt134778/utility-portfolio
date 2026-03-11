using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using PortfolioBuilder.Domain.Entities;

namespace PortfolioBuilder.Infrastructure.Persistence.Configurations;

public class MediaConfiguration : IEntityTypeConfiguration<Media>
{
    public void Configure(EntityTypeBuilder<Media> builder)
    {
        builder.ToTable("media");
        builder.HasKey(m => m.Id);
        builder.Property(m => m.FileName).HasMaxLength(255).IsRequired();
        builder.Property(m => m.StoragePath).IsRequired();
        builder.Property(m => m.MimeType).HasMaxLength(100);
    }
}

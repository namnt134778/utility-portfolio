using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using PortfolioBuilder.Domain.Entities;

namespace PortfolioBuilder.Infrastructure.Persistence.Configurations;

public class PortfolioBlockConfiguration : IEntityTypeConfiguration<PortfolioBlock>
{
    public void Configure(EntityTypeBuilder<PortfolioBlock> builder)
    {
        builder.ToTable("portfolio_blocks");
        builder.HasKey(b => b.Id);
        builder.Property(b => b.BlockType).HasMaxLength(50).IsRequired();
        builder.Property(b => b.Content).IsRequired();
        builder.HasOne(b => b.Portfolio).WithMany(p => p.Blocks).HasForeignKey(b => b.PortfolioId).OnDelete(DeleteBehavior.Cascade);
    }
}

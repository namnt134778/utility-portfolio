using Microsoft.EntityFrameworkCore;
using PortfolioBuilder.Domain.Entities;

namespace PortfolioBuilder.Infrastructure.Persistence;

public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

    public DbSet<User> Users => Set<User>();
    public DbSet<Portfolio> Portfolios => Set<Portfolio>();
    public DbSet<PortfolioBlock> PortfolioBlocks => Set<PortfolioBlock>();
    public DbSet<Template> Templates => Set<Template>();
    public DbSet<Media> Media => Set<Media>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.ApplyConfigurationsFromAssembly(typeof(AppDbContext).Assembly);
    }
}

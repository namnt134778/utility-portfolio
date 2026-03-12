using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using PortfolioBuilder.Application.Interfaces;
using PortfolioBuilder.Infrastructure.Persistence;
using PortfolioBuilder.Infrastructure.Persistence.Repositories;
using PortfolioBuilder.Infrastructure.Auth;
using PortfolioBuilder.Infrastructure.Supabase;

namespace PortfolioBuilder.Infrastructure;

public static class DependencyInjection
{
    public static IServiceCollection AddInfrastructure(this IServiceCollection services, IConfiguration configuration)
    {
        services.AddDbContext<AppDbContext>(options =>
            options.UseNpgsql(configuration.GetConnectionString("DefaultConnection")));

        services.AddScoped<IUserRepository, UserRepository>();
        services.AddScoped<IPortfolioRepository, PortfolioRepository>();
        services.AddScoped<ITemplateRepository, TemplateRepository>();
        services.AddScoped<IPortfolioBlockRepository, PortfolioBlockRepository>();
        services.AddScoped<IStorageService, SupabaseStorageService>();
        services.AddScoped<IAuthService, SupabaseAuthService>();

        return services;
    }
}

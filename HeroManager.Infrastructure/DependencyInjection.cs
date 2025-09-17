using HeroManager.Application.Abstractions;
using HeroManager.Application.Services;
using HeroManager.Domain.Abstractions;
using HeroManager.Infrastructure.Data;
using HeroManager.Infrastructure.Repositories;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;

namespace HeroManager.Infrastructure;

public static class DependencyInjection
{
    public static IServiceCollection AddInfrastructure(this IServiceCollection services, string connectionString)
    {
        services.AddDbContext<AppDbContext>(opt => opt.UseSqlite(connectionString));

        services.AddScoped<IHeroiRepository, HeroiRepository>();
        services.AddScoped<ISuperpoderRepository, SuperpoderRepository>();
        services.AddScoped<IUnitOfWork, UnitOfWork>();

        // Services da Application
        services.AddScoped<HeroiService>();
        services.AddScoped<SuperpoderService>();

        return services;
    }
}

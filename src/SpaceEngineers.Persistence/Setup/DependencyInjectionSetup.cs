using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using SpaceEngineers.Application.Interfaces;

namespace SpaceEngineers.Persistence.Setup;

public static class DependencyInjectionSetup
{
    public static IServiceCollection SetupPersistence(this IServiceCollection services)
    {
        services.AddDbContext<ApplicationDbContext>(opt =>
        {
            opt.UseSqlite($"Data Source={Path.Combine(AppContext.BaseDirectory, "requirements.db")}");
#if DEBUG
            opt.EnableDetailedErrors();
            opt.EnableSensitiveDataLogging();
#endif
        });
        services.AddScoped<IUnitOfWork>(sp => sp.GetRequiredService<ApplicationDbContext>());
        services.AddScoped<IRepository, Repository>();

        return services;
    }
}
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using PersonenVerwaltung.Application.Interfaces;
using PersonenVerwaltung.Infrastructure.Persistence;
using PersonenVerwaltung.Infrastructure.Repositories;

namespace PersonenVerwaltung.Infrastructure;

public static class DependencyInjection
{
    public static IServiceCollection AddInfrastructure(
        this IServiceCollection services,
        string connectionString)
    {
        services.AddDbContext<PersonenDbContext>(options =>
            options.UseNpgsql(connectionString));

        services.AddScoped<IPersonRepository, PersonRepository>();

        return services;
    }
}

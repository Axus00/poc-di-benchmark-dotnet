using Microsoft.Extensions.DependencyInjection;
using Poc.Application.Abstractions;
using Poc.Infrastructure.Repository;
using Poc.Infrastructure.Seed.Bogus;
using Scrutor;

namespace Poc.Infrastructure;

public static class Injection
{
    public static IServiceCollection AddInfrastructure(this IServiceCollection services)
    {
        services.Scan(scan =>
            scan.FromAssemblyOf<UserSeedService>()
                .AddClasses(c => c.Where(t => t.Name.EndsWith("Service")))
                .AsImplementedInterfaces()
                .WithSingletonLifetime()
        );
        
        services.Scan(scan =>
            scan.FromAssemblyOf<UserRepository>()
                .AddClasses(c => c.Where(t => t.Name.EndsWith("Repository")))
                .AsImplementedInterfaces()
                .WithScopedLifetime()
        );

        return services;
    }
}

using Microsoft.Extensions.DependencyInjection;

namespace Poc.Domain;

public static class Injection
{
    public static IServiceCollection AddDomain(this IServiceCollection services)
    {
        return services;
    }
}

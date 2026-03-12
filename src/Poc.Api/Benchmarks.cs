using BenchmarkDotNet.Attributes;
using Poc.Application;
using Poc.Application.Services.User;
using Poc.Domain;
using Poc.Infrastructure;

namespace Poc.Api;

[MemoryDiagnoser]
public class Benchmarks
{
    private ServiceProvider _serviceProvider = default!;

    [GlobalSetup]
    public void Setup()
    {
        _serviceProvider = BuildServiceProvider();
    }

    [GlobalCleanup]
    public void Cleanup()
    {
        _serviceProvider.Dispose();
    }

    [Benchmark]
    public int BuildContainer()
    {
        using var provider = BuildServiceProvider();
        return provider.GetHashCode();
    }

    [Benchmark]
    public IUserService ResolveUserService()
    {
        using var scope = _serviceProvider.CreateScope();
        return scope.ServiceProvider.GetRequiredService<IUserService>();
    }

    [Benchmark]
    public async Task<int> ResolveAndExecuteUserService()
    {
        using var scope = _serviceProvider.CreateScope();
        var service = scope.ServiceProvider.GetRequiredService<IUserService>();
        var result = await service.GetUsersAsync();
        return result.Data?.Count ?? 0;
    }
    
    private static ServiceProvider BuildServiceProvider()
    {
        var services = new ServiceCollection();
        services
            .AddApplication()
            .AddDomain()
            .AddInfrastructure();

        return services.BuildServiceProvider();
    }
}

using System.Reflection;
using BenchmarkDotNet.Running;
using Poc.Api;
using Poc.Application;
using Poc.Domain;
using Poc.Infrastructure;

var benchmarkMode = args.Contains("--benchmark", StringComparer.OrdinalIgnoreCase);
if (benchmarkMode)
{
    var benchmarkArgs = args
        .Where(arg => !string.Equals(arg, "--benchmark", StringComparison.OrdinalIgnoreCase))
        .ToArray();

    BenchmarkSwitcher.FromAssembly(Assembly.GetExecutingAssembly())
        .Run(benchmarkArgs);
    return;
}

var builder = WebApplication.CreateBuilder(args);

builder.Services
    .AddApi()
    .AddApplication()
    .AddDomain()
    .AddInfrastructure();

var app = builder.Build();

app.UseApi();

app.Run();
    

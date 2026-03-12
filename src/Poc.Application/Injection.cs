using FluentValidation;
using Microsoft.Extensions.DependencyInjection;
using Poc.Application.Common.Validations;
using Poc.Application.DTOs;
using Poc.Application.Services.User;
using Poc.Application.Utilities;
using Scrutor;

namespace Poc.Application;

public static class Injection
{
    public static IServiceCollection AddApplication(this IServiceCollection services)
    {
        //services.AddScoped<IRegexPatterns, RegexPatterns>();
        //services.AddScoped<IValidator<UserDto>, UserDtoValidator>();
        //services.AddScoped<IUserService, UserService>();

        services.Scan(scan =>
            scan.FromAssemblyOf<IRegexPatterns>()
                .AddClasses(c => c.Where(t => t.IsAssignableTo(typeof(IRegexPatterns))))
                .AsImplementedInterfaces()
                .WithScopedLifetime()
        );

        services.Scan(scan =>
            scan.FromAssemblyOf<IUserService>()
                .AddClasses(c => c.Where(t => t.Name.EndsWith("Service")))
                .AsImplementedInterfaces()
                .WithScopedLifetime()
        );

        services.Scan(scan =>
            scan.FromAssemblyOf<UserDtoValidator>()
                .AddClasses(c => c.Where(t => t.Name.EndsWith("Validator")))
                .AsImplementedInterfaces()
                .WithScopedLifetime()
        );
        

        return services;
    }
}

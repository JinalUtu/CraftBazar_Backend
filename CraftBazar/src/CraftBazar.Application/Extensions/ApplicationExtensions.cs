using CraftBazar.Application.Common.Dispatchers;
using FluentValidation;
using Microsoft.Extensions.DependencyInjection;

namespace CraftBazar.Application.Extensions;

public static class ApplicationExtensions
{
    public static IServiceCollection AddApplication(
        this IServiceCollection services)
    {
        services.AddScoped<ICommandDispatcher, CommandDispatcher>();

        services.AddScoped<IQueryDispatcher, QueryDispatcher>();

        services.AddScoped(typeof(ValidationBehaviour<>));

        services.AddValidatorsFromAssembly(
            typeof(ApplicationExtensions).Assembly);

        return services;
    }
}
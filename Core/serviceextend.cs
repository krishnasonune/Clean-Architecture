using System;
using Data.Repository;
using Domain.Interface;
using Microsoft.Extensions.DependencyInjection;

namespace Core;

public static class serviceextend
{
    public static IServiceCollection AddCoreServices(this IServiceCollection services)
    {
        services.AddScoped<IAppConfig, AppConfig>();
        services.AddScoped<IMovieRepository, MovieRepository>();
        services.AddScoped<CoreLogic>();
        return services;
    }
}

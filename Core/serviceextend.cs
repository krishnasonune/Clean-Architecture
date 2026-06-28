using System;
using Data.Models;
using Data.Repository;
using Domain.Interface;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace Core;

public static class Serviceextend
{
    public static IServiceCollection AddCoreServices(this IServiceCollection services, ConfigurationManager config, string[] args)
    {
        services.Configure<AppConfig>(opt => {
            config.GetRequiredSection("AppConfig").Bind(opt);
            opt.System = args[0];
        });
        services.AddDbContext<PostgresContext>(opt =>
        {
            opt.UseNpgsql(config.GetConnectionString("PGSql"));
        });
        services.AddScoped<IMovieRepository, MovieRepository>();
        services.AddScoped<CoreLogic>();
        return services;
    }
}

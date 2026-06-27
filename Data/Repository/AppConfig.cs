using System;
using Domain.Interface;
using Microsoft.Extensions.Configuration;

namespace Data.Repository;

public class AppConfig : IAppConfig
{
    private readonly IConfiguration _configuration;
    public AppConfig(IConfiguration configuration)
    {
        _configuration = configuration;
    }

    public string Title => _configuration["Title"] ?? throw new NotImplementedException();
}


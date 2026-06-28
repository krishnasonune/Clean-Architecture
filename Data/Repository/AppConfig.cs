using System;
using Domain.Interface;
using Microsoft.Extensions.Configuration;

namespace Data.Repository;

public class AppConfig : IAppConfig
{
    public string Title {get; set;}
    public double Ratings {get; set;}
    public string System {get; set;} = string.Empty;
}


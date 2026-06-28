using System;

namespace Domain.Interface;

public interface IAppConfig
{
    string Title { get; set;}
    double Ratings { get; set;}
    string System { get; set;}
}

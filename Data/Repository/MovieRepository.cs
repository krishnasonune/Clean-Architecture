using System;
using Domain.DTO;
using Domain.Interface;

namespace Data.Repository;

public class MovieRepository : IMovieRepository
{
    private readonly IAppConfig _appConfig;
    public MovieRepository(IAppConfig appConfig)
    {
        _appConfig = appConfig;
    }
    public string getTitle()
    {
        return _appConfig.Title;
    }
}

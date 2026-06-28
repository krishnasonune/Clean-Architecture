using System;
using Data.Models;
using Domain.DTO;
using Domain.Interface;
using Microsoft.Extensions.Options;

namespace Data.Repository;

public class MovieRepository : IMovieRepository
{
    private readonly IAppConfig _appConfig;
    private readonly PostgresContext _context;
    public MovieRepository(IOptions<AppConfig> appConfig, PostgresContext context)
    {
        _appConfig = appConfig.Value;
        _context = context;
    }
    public string getTitle()
    {
        return _context.Movies.FirstOrDefault()?.Title ?? string.Empty;
    }

    public bool addMovie()
    {
        Movie movie = new Movie
        {
            Title = string.Concat(_appConfig.Title,DateTime.Now.ToString("yyyyMMddHHmmss")),
            Rating = _appConfig.Ratings
        };
        _context.Movies.Add(movie);
        _context.SaveChanges();
        return true;
    }
}

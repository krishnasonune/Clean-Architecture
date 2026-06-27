using Domain.DTO;
using Domain.Interface;

namespace Core;

public class CoreLogic 
{
    private readonly IMovieRepository _movieRepository;
    public CoreLogic(IMovieRepository movieRepository)
    {
        _movieRepository = movieRepository;
    }

    public void Run()
    {
        Movies movies = new(){Title = "Inception"};
        var res = _movieRepository.getTitle();
        Console.WriteLine($"Movie: {res}");
    }
}

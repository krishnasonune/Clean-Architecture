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
        var result = _movieRepository.addMovie();
        Console.WriteLine($"Movie Added: {result}");
        var title = _movieRepository.getTitle();
        Console.WriteLine($"Movie Title: {title}");
    }
}

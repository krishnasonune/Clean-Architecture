using System;
using Domain.DTO;

namespace Domain.Interface;

public interface IMovieRepository
{
    string getTitle();
    bool addMovie();
}

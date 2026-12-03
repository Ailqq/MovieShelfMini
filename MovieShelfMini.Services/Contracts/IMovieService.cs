using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using MovieShelfMini.Data.Entities;
using MovieShelfMini.Services.DTOs.Movies;

namespace MovieShelfMini.Services.Contracts
{
    public interface IMovieService
    {
        Task<List<MoviesIndexDto>> GetAll();

        Task Create(MoviesCreateDto dto);

        Task<bool> MovieExists(string title, int year);
    }
}

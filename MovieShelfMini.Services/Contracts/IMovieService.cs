using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using MovieShelfMini.Services.DTOs.Movies;

namespace MovieShelfMini.Services.Contracts
{
    public interface IMovieService
    {
        Task<List<MoviesIndexDto>> GetAll();
        Task Create(MoviesCreateDto dto); 
        Task<bool> MovieExists(string title, int year);

        Task<bool> Update(Guid id, MoviesUpdateDto dto);

       Task<MoviesUpdateDto?> GetById(Guid id);

        Task<bool> Delete(Guid id);
    }
}

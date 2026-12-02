using MovieShelfMini.Services.DTOs.Movies;

namespace MovieShelfMini.WEB.Models.Movies
{
    public class MoviesIndexViewModel
    {
        public IReadOnlyList<MoviesIndexDto> Movies = new List<MoviesIndexDto>();
    }
}

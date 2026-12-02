using MovieShelfMini.Services.DTOs.Directors;

namespace MovieShelfMini.WEB.Models.Directors
{
    public class DirectorsIndexViewModel
    {
        public IReadOnlyList<DirectorsIndexDto> Directors = new List<DirectorsIndexDto>();
    }
}

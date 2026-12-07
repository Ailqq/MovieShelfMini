using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MovieShelfMini.Services.DTOs.Movies
{
    public class MoviesUpdateDto
    {
        public string Title { get; set; } = string.Empty;

        public string DirectorName { get; set; } = string.Empty;

        public string Genre { get; set; } = string.Empty;

        public int Year { get; set; }

        public int Duration { get; set; }
    }
}

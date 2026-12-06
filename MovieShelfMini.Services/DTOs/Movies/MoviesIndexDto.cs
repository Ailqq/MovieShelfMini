using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MovieShelfMini.Services.DTOs.Movies
{
    public class MoviesIndexDto
    {
        public Guid MovieId { get; set; }
        public string Title { get; set; } = string.Empty;
        public string DirectorName { get; set; } = string.Empty;
        public string Genre { get; set; } = string.Empty;
        public int Year { get; set; }
        public int Duration { get; set; }
    }
}


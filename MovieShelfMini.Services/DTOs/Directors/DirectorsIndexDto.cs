using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MovieShelfMini.Services.DTOs.Directors
{
    public class DirectorsIndexDto
    {
        public Guid DirectorId { get; set; }
        public string Name { get; set; } = string.Empty;
        public int MoviesCount { get; set; }
    }
}

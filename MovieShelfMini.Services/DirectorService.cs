using MovieShelfMini.Data.Entities;
using MovieShelfMini.Data;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using MovieShelfMini.Services.Contracts;
using Microsoft.EntityFrameworkCore;
using MovieShelfMini.Services.DTOs.Directors;

namespace MovieShelfMini.Services
{
    public class DirectorService:IDirectorService
    {
        private readonly MovieDbContext _context;

        public DirectorService(MovieDbContext context)
        {
            _context = context;
        }

        public  Task<List<DirectorsIndexDto>> GetAll()
        {
            return _context.Directors
                .OrderBy(d => d.Name)
                .Select(d => new DirectorsIndexDto
                {
                    DirectorId = d.DirectorId,
                    Name = d.Name,
                    MoviesCount = d.Movies.Count
                })
                .ToListAsync();
        }

        public async Task Create(DirectorsCreateDto dto)
        {
            var director = new Director
            {
                DirectorId = Guid.NewGuid(),
                Name = dto.Name
            };

            await _context.Directors.AddAsync(director);
            await _context.SaveChangesAsync();
        }
        public async Task<bool> DirectorExists(string name)
        {
            return await _context.Directors.AnyAsync(d => d.Name == name);
        }
    }
}

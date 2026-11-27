using MovieShelfMini.Data.Entities;
using MovieShelfMini.Data;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using MovieShelfMini.Services.Contracts;
using Microsoft.EntityFrameworkCore;

namespace MovieShelfMini.Services
{
    public class DirectorService:IDirectorService
    {
        private readonly MovieDbContext _context;

        public DirectorService(MovieDbContext context)
        {
            _context = context;
        }

        public async Task<IEnumerable<Director>> GetAll()
        {
            return await _context.Directors
                .Include(d => d.Movies)
                .ToListAsync();
        }

        public async Task Create(string name)
        {
            var director = new Director
            {
                DirectorId = Guid.NewGuid(),
                Name = name
            };

            await _context.Directors.AddAsync(director);
            await _context.SaveChangesAsync();
        }
    }
}

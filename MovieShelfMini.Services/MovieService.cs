using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using MovieShelfMini.Data;
using MovieShelfMini.Data.Entities;
using MovieShelfMini.Services.Contracts;
using MovieShelfMini.Services.DTOs.Movies;


namespace MovieShelfMini.Services
{
    public class MovieService : IMovieService
    {
        private readonly MovieDbContext _db;

        public MovieService(MovieDbContext context)
        {
            _db = context;
        }

        public async Task Create(MoviesCreateDto dto)
        {
            var existingDirector = await _db.Directors
                .FirstOrDefaultAsync(d => d.Name == dto.DirectorName);

            if (existingDirector is null)
            {
                existingDirector = new Director
                {
                    DirectorId = Guid.NewGuid(),
                    Name = dto.DirectorName
                };

                _db.Directors.Add(existingDirector);
            }

            var movie = new Movie
            {
                MovieId = Guid.NewGuid(),
                Title = dto.Title,
                Genre = dto.Genre,
                Year = dto.Year,
                Duration = dto.Duration,
                DirectorId = existingDirector.DirectorId,
                Director = existingDirector
            };

            _db.Movies.Add(movie);
            await _db.SaveChangesAsync();
        }

        public Task<List<MoviesIndexDto>> GetAll()
        {
            return _db.Movies
                 .OrderBy(m => m.Title)
                 .Select(m => new MoviesIndexDto
                 {
                     MovieId = m.MovieId,
                     Title = m.Title,
                     DirectorName = m.Director.Name,
                     Genre = m.Genre,
                     Year = m.Year,
                     Duration = m.Duration
                 })
                 .ToListAsync();
        }
        public Task<bool> MovieExists(string title, int year)
        {
            return _db.Movies
                .AnyAsync(m => m.Title == title && m.Year == year);
        }
        public Task<MoviesUpdateDto?> GetById(Guid id)
        {
            return _db.Movies
                .Where(m => m.MovieId == id)
                .Select(m => new MoviesUpdateDto
                {
                    Title = m.Title,
                    DirectorName = m.Director.Name,
                    Genre = m.Genre,
                    Year = m.Year,
                    Duration = m.Duration
                })
                .FirstOrDefaultAsync();
        }
        public async Task<bool> Delete(Guid id)
        {
            var movieToDelete = await _db.Movies
                .FirstOrDefaultAsync(m => m.MovieId == id);

            if (movieToDelete is null)
            {
                return false;
            }

            _db.Movies.Remove(movieToDelete);
            await _db.SaveChangesAsync();
            return true;
        }

        public async Task<bool> Update(Guid id, MoviesUpdateDto dto)
        {
            var movieToUpdate = await _db.Movies
                .FirstOrDefaultAsync(m => m.MovieId == id);

            if (movieToUpdate is null)
            {
                return false;
            }

            if ((dto.Title != movieToUpdate.Title || dto.Year != movieToUpdate.Year)
                && await MovieExists(dto.Title, dto.Year))
            {
                return false;
            }

            var existingDirector = await _db.Directors
                .FirstOrDefaultAsync(d => d.Name == dto.DirectorName);

            if (existingDirector is null)
            {
                existingDirector = new Director
                {
                    DirectorId = Guid.NewGuid(),
                    Name = dto.DirectorName
                };

                _db.Directors.Add(existingDirector);
            }

            movieToUpdate.Title = dto.Title;
            movieToUpdate.Genre = dto.Genre;
            movieToUpdate.Year = dto.Year;
            movieToUpdate.Duration = dto.Duration;
            movieToUpdate.DirectorId = existingDirector.DirectorId;
            movieToUpdate.Director = existingDirector;

            await _db.SaveChangesAsync();
            return true;
        }
    }
}

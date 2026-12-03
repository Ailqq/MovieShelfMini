using MovieShelfMini.Data.Entities;
using MovieShelfMini.Data;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using MovieShelfMini.Services.Contracts;
using Microsoft.EntityFrameworkCore;
using MovieShelfMini.Services.DTOs.Rentals;

namespace MovieShelfMini.Services
{
    public class RentalService:IRentalService
    {
        private readonly MovieDbContext _context;

        public RentalService(MovieDbContext context)
        {
            _context = context;
        }

        public Task<List<RentalsIndexDto>> GetAll()
        {
            return _context.Rentals
                 .OrderByDescending(r => r.RentalDate)
                 .Select(r => new RentalsIndexDto
                 {
                     MovieId = r.MovieId,
                     ViewerId = r.ViewerId,
                     MovieTitle = r.Movie.Title,
                     ViewerFullName = r.Viewer.FullName,
                     RentalDate = r.RentalDate,
                     ReturnDate = r.ReturnDate
                 })
                 .ToListAsync();
        }

        public async Task Create(RentalsCreateDto dto)
        {
            var rental = new Rental
            {
                MovieId = dto.MovieId,
                ViewerId = dto.ViewerId,
                RentalDate = dto.RentalDate,
                ReturnDate = null
            };

            await _context.Rentals.AddAsync(rental);
            await _context.SaveChangesAsync();
        }

        public async Task ReturnMovie(Guid movieId, Guid viewerId, DateTime returnDate)
        {
            var rental = await _context.Rentals
                .FirstOrDefaultAsync(r => r.MovieId == movieId
                                       && r.ViewerId == viewerId
                                       && r.ReturnDate == null);

            if (rental != null)
            {
                rental.ReturnDate = returnDate;
                await _context.SaveChangesAsync();
            }
        }
        public async Task<bool> RentalExists(Guid movieId, Guid viewerId)
        {
            return await _context.Rentals
                .AnyAsync(r => r.MovieId == movieId && r.ViewerId == viewerId);
        }
    }
}

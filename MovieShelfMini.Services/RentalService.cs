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
    public class RentalService:IRentalService
    {
        private readonly MovieDbContext _context;

        public RentalService(MovieDbContext context)
        {
            _context = context;
        }

        public async Task<IEnumerable<Rental>> GetAll()
        {
            return await _context.Rentals
                .Include(r => r.Movie)
                .Include(r => r.Viewer)
                .ToListAsync();
        }

        public async Task Create(Guid movieId, Guid viewerId, DateTime rentalDate)
        {
            var rental = new Rental
            {
                MovieId = movieId,
                ViewerId = viewerId,
                RentalDate = rentalDate,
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
    }
}

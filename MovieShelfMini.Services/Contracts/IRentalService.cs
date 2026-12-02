using MovieShelfMini.Data.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using MovieShelfMini.Services.DTOs.Rentals;

namespace MovieShelfMini.Services.Contracts
{
    public interface IRentalService
    {
        Task<List<RentalsIndexDto>> GetAll();
        Task Create(Guid movieId, Guid viewerId, DateTime rentalDate);
        Task ReturnMovie(Guid movieId, Guid viewerId, DateTime returnDate);
    }
}

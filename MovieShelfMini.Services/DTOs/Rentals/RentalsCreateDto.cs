using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MovieShelfMini.Services.DTOs.Rentals
{
    public class RentalsCreateDto
    {
        public Guid MovieId { get; set; }
        public Guid ViewerId { get; set; }
        public DateTime RentalDate { get; set; }
    }
}

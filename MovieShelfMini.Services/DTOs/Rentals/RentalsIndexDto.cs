using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MovieShelfMini.Services.DTOs.Rentals
{
    public class RentalsIndexDto
    {
        public Guid MovieId { get; set; }
        public Guid ViewerId { get; set; }
        public string MovieTitle { get; set; } = string.Empty;
        public string ViewerFullName { get; set; } = string.Empty;
        public DateTime RentalDate { get; set; }
        public DateTime? ReturnDate { get; set; }
    }
}

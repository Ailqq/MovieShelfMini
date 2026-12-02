using MovieShelfMini.Services.DTOs.Rentals;

namespace MovieShelfMini.WEB.Models.Rentals
{
    public class RentalsIndexViewModel
    {
        public IReadOnlyList<RentalsIndexDto> Rentals = new List<RentalsIndexDto>();
    }
}

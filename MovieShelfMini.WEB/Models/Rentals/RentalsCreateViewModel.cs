using System.ComponentModel.DataAnnotations;

namespace MovieShelfMini.WEB.Models.Rentals
{
    public class RentalsCreateViewModel
    {
        [Required(ErrorMessage = "Изберете филм.")]
        [Display(Name = "Филм")]
        public Guid MovieId { get; set; }

        [Required(ErrorMessage = "Изберете зрител.")]
        [Display(Name = "Зрител")]
        public Guid ViewerId { get; set; }

        [Required(ErrorMessage = "Датата на наемане е задължителна.")]
        [DataType(DataType.Date)]
        [Display(Name = "Дата на наемане")]
        public DateTime RentalDate { get; set; } = DateTime.Today;
    }
}

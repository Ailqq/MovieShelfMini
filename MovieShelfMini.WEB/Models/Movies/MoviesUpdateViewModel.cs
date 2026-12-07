using MovieShelfMini.WEB.Validation.MovieValidations;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel;

namespace MovieShelfMini.WEB.Models.Movies
{
    public class MoviesUpdateViewModel
    {
        [Required(ErrorMessage = "{0} е задължително поле")]
        [Display(Name = "Заглавие")]
        public string Title { get; set; } = string.Empty;

        [Required(ErrorMessage = "Полето {0} е задължително.")]
        [Display(Name = "Режисьор")]
        public string DirectorName { get; set; } = string.Empty;

        [Required(ErrorMessage = "{0} е задължително поле")]
        [Display(Name = "Жанр")]
        public string Genre { get; set; } = string.Empty;

        [Required(ErrorMessage = "{0} е задължително поле")]
        [DisplayName("Година")]
        [ReleaseYear(1888)]
        public int Year { get; set; }

        [Required(ErrorMessage = "{0} е задължително поле")]
        [DisplayName("Продължителност (мин)")]
        [Range(1, 600, ErrorMessage = "Между {1} и {2} трябва да е полето {0}")]
        public int Duration { get; set; }
    }
}

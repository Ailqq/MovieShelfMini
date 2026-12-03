using System.ComponentModel.DataAnnotations;

namespace MovieShelfMini.WEB.Models.Movies
{
    public class MoviesCreateViewModel
    {
        [Required(ErrorMessage = "Заглавието е задължително.")]
        [StringLength(150, MinimumLength = 2, ErrorMessage = "Заглавието трябва да е между 2 и 150 символа.")]
        [Display(Name = "Заглавие")]
        public string Title { get; set; } = string.Empty;

        [Required(ErrorMessage = "Името на режисьора е задължително.")]
        [StringLength(100, MinimumLength = 2, ErrorMessage = "Името на режисьора трябва да е между 2 и 100 символа.")]
        [Display(Name = "Режисьор")]
        public string DirectorName { get; set; } = string.Empty;

        [Required(ErrorMessage = "Жанрът е задължителен.")]
        [StringLength(50, ErrorMessage = "Жанрът не може да надвишава 50 символа.")]
        [Display(Name = "Жанр")]
        public string Genre { get; set; } = string.Empty;

        [Required(ErrorMessage = "Годината е задължителна.")]
        [Range(1888, 2100, ErrorMessage = "Годината трябва да е между 1888 и 2100.")]
        [Display(Name = "Година")]
        public int Year { get; set; } = DateTime.Now.Year;

        [Required(ErrorMessage = "Продължителността е задължителна.")]
        [Range(1, 600, ErrorMessage = "Продължителността трябва да е между 1 и 600 минути.")]
        [Display(Name = "Продължителност (мин)")]
        public int Duration { get; set; }
    }
}

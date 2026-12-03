using System.ComponentModel.DataAnnotations;

namespace MovieShelfMini.WEB.Models.Viewers
{
    public class ViewersCreateViewModel
    {
        [Required(ErrorMessage = "Пълното име на зрителя е задължително.")]
        [StringLength(100, MinimumLength = 2, ErrorMessage = "Името трябва да е между 2 и 100 символа.")]
        [Display(Name = "Пълно име")]
        public string FullName { get; set; } = string.Empty;
    }
}

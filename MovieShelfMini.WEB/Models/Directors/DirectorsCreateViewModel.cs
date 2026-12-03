using System.ComponentModel.DataAnnotations;

namespace MovieShelfMini.WEB.Models.Directors
{
    public class DirectorsCreateViewModel
    {
        [Required(ErrorMessage = "Името на режисьора е задължително.")]
        [StringLength(100, MinimumLength = 2, ErrorMessage = "Името трябва да е между 2 и 100 символа.")]
        [Display(Name = "Име на режисьор")]
        public string Name { get; set; } = string.Empty;
    }
}

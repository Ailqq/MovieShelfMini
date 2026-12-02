using MovieShelfMini.Services.DTOs.Viewers;

namespace MovieShelfMini.WEB.Models.Viewers
{
    public class ViewersIndexViewModel
    {
        public IReadOnlyList<ViewersIndexDto> Viewers = new List<ViewersIndexDto>();
    }
}

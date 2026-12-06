using MovieShelfMini.Services.DTOs.Directors;
using MovieShelfMini.Services.DTOs.Movies;
using MovieShelfMini.Services.DTOs.Rentals;
using MovieShelfMini.Services.DTOs.Viewers;
using MovieShelfMini.WEB.Models.Directors;
using MovieShelfMini.WEB.Models.Movies;
using MovieShelfMini.WEB.Models.Rentals;
using MovieShelfMini.WEB.Models.Viewers;
using AutoMapper;


namespace MovieShelfMini.WEB.Mapings
{
    public class WebProfile:Profile
    {
        public WebProfile()
        {
            CreateMap<MoviesCreateDto, MoviesCreateViewModel>()
                .ReverseMap();

            CreateMap<DirectorsCreateDto, DirectorsCreateViewModel>()
                .ReverseMap();

            CreateMap<ViewersCreateDto, ViewersCreateViewModel>()
                .ReverseMap();

            CreateMap<RentalsCreateDto, RentalsCreateViewModel>()
                .ReverseMap();
        }
    }
}

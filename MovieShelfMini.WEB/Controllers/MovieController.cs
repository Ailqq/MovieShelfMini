using AutoMapper;
using Microsoft.AspNetCore.Mvc;
using MovieShelfMini.Services.Contracts;
using MovieShelfMini.Services.DTOs.Movies;
using MovieShelfMini.WEB.Models.Movies;

namespace MovieShelfMini.WEB.Controllers
{
    public class MovieController:Controller
    {
        private readonly IMovieService _movieService;
        private readonly IMapper _mapper;

        public MovieController(IMovieService movieService, IMapper mapper)
        {
            _movieService = movieService;
            _mapper = mapper;
        }

        public async Task<IActionResult> Index()
        {
            var model = new MoviesIndexViewModel
            {
                Movies = await _movieService.GetAll()
            };

            return View(model);
        }

        [HttpGet]
        public IActionResult Create()
        {
            var model = new MoviesCreateViewModel();
            return View(model);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(MoviesCreateViewModel model)
        {
            if (!ModelState.IsValid)
            {
                return View(model);
            }

            if (await _movieService.MovieExists(model.Title, model.Year))
            {
                ModelState.AddModelError(
                    string.Empty,
                    "Филм с това заглавие и година вече съществува.");
                return View(model);
            }

            var movieDto = _mapper.Map<MoviesCreateDto>(model);
            await _movieService.Create(movieDto);

            return RedirectToAction(nameof(Index));
        }
    }
}

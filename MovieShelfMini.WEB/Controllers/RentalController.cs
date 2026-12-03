using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.AspNetCore.Mvc;
using MovieShelfMini.Services.Contracts;
using MovieShelfMini.WEB.Models.Rentals;
using AutoMapper;
using MovieShelfMini.Services.DTOs.Rentals;

namespace MovieShelfMini.WEB.Controllers
{
    public class RentalController:Controller
    {
        private readonly IRentalService _rentalService;
        private readonly IMovieService _movieService;
        private readonly IViewerService _viewerService;
        private readonly IMapper _mapper;

        public RentalController(
            IRentalService rentalService,
            IMovieService movieService,
            IViewerService viewerService,IMapper mapper)
        {
            _rentalService = rentalService;
            _movieService = movieService;
            _viewerService = viewerService; 
            _mapper = mapper;
        }

        public async Task<IActionResult> Index()
        {
            var model = new RentalsIndexViewModel
            {
                Rentals = await _rentalService.GetAll()
            };

            return View(model);
        }

        [HttpGet]
        public async Task<IActionResult> Create()
        {
            await PopulateSelectLists();
            var model = new RentalsCreateViewModel();
            return View(model);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(RentalsCreateViewModel model)
        {
            if (model.MovieId == Guid.Empty)
            {
                ModelState.AddModelError(nameof(model.MovieId), "Изберете филм.");
            }

            if (model.ViewerId == Guid.Empty)
            {
                ModelState.AddModelError(nameof(model.ViewerId), "Изберете зрител.");
            }

            if (!ModelState.IsValid)
            {
                await PopulateSelectLists(model.MovieId, model.ViewerId);
                return View(model);
            }

            if (await _rentalService.RentalExists(model.MovieId, model.ViewerId))
            {
                ModelState.AddModelError(
                    string.Empty,
                    "Този зрител вече има регистриран наем за този филм.");
                await PopulateSelectLists(model.MovieId, model.ViewerId);
                return View(model);
            }

            var rentalDto = _mapper.Map<RentalsCreateDto>(model);
            await _rentalService.Create(rentalDto);

            return RedirectToAction(nameof(Index));
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Return(Guid movieId, Guid viewerId)
        {
            await _rentalService.ReturnMovie(movieId, viewerId, DateTime.UtcNow);
            return RedirectToAction(nameof(Index));
        }

        private async Task PopulateSelectLists(Guid? selectedMovieId = null, Guid? selectedViewerId = null)
        {
            var movies = await _movieService.GetAll();
            var viewers = await _viewerService.GetAll();

            ViewBag.Movies = new SelectList(movies, "MovieId", "Title", selectedMovieId);
            ViewBag.Viewers = new SelectList(viewers, "ViewerId", "FullName", selectedViewerId);
        }
    }
}

using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.AspNetCore.Mvc;
using MovieShelfMini.Services.Contracts;
using MovieShelfMini.WEB.Models.Rentals;

namespace MovieShelfMini.WEB.Controllers
{
    public class RentalController:Controller
    {
        private readonly IRentalService _rentalService;
        private readonly IMovieService _movieService;
        private readonly IViewerService _viewerService;

        public RentalController(
            IRentalService rentalService,
            IMovieService movieService,
            IViewerService viewerService)
        {
            _rentalService = rentalService;
            _movieService = movieService;
            _viewerService = viewerService;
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
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(Guid movieId, Guid viewerId, DateTime? rentalDate)
        {
            if (movieId == Guid.Empty)
            {
                ModelState.AddModelError(nameof(movieId), "Изберете филм.");
            }

            if (viewerId == Guid.Empty)
            {
                ModelState.AddModelError(nameof(viewerId), "Изберете зрител.");
            }

            if (!ModelState.IsValid)
            {
                await PopulateSelectLists(movieId, viewerId);
                return View();
            }

            await _rentalService.Create(movieId, viewerId, rentalDate ?? DateTime.UtcNow);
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

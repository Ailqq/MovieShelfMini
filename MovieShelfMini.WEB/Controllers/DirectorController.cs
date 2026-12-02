using Microsoft.AspNetCore.Mvc;
using MovieShelfMini.Services.Contracts;
using MovieShelfMini.WEB.Models.Directors;

namespace MovieShelfMini.WEB.Controllers
{
    public class DirectorController:Controller
    {
        private readonly IDirectorService _directorService;

        public DirectorController(IDirectorService directorService)
        {
            _directorService = directorService;
        }

        public async Task<IActionResult> Index()
        {
            var model = new DirectorsIndexViewModel
            {
                Directors = await _directorService.GetAll()
            };

            return View(model);
        }

        [HttpGet]
        public IActionResult Create()
        {
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(string name)
        {
            if (string.IsNullOrWhiteSpace(name))
            {
                ModelState.AddModelError(nameof(name), "Името на режисьора е задължително.");
                return View();
            }

            await _directorService.Create(name.Trim());
            return RedirectToAction(nameof(Index));
        }
    }
}

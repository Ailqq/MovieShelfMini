using AutoMapper;
using Microsoft.AspNetCore.Mvc;
using MovieShelfMini.Services.Contracts;
using MovieShelfMini.Services.DTOs.Directors;
using MovieShelfMini.WEB.Models.Directors;

namespace MovieShelfMini.WEB.Controllers
{
    public class DirectorController:Controller
    {
        private readonly IDirectorService _directorService;
        private readonly IMapper _mapper;
        public DirectorController(IDirectorService directorService, IMapper mapper)
        {
            _directorService = directorService;
            _mapper = mapper;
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
            var model = new DirectorsCreateViewModel();
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(DirectorsCreateViewModel model)
        {
            if (!ModelState.IsValid)
            {
                return View(model);
            }

            if (await _directorService.DirectorExists(model.Name))
            {
                ModelState.AddModelError(
                    string.Empty,
                    "Режисьор с това име вече съществува.");
                return View(model);
            }

            var directorDto = _mapper.Map<DirectorsCreateDto>(model);
            await _directorService.Create(directorDto);

            return RedirectToAction(nameof(Index));
        }
    }
}

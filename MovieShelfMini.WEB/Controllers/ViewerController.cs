using AutoMapper;
using Microsoft.AspNetCore.Mvc;
using MovieShelfMini.Services.Contracts;
using MovieShelfMini.Services.DTOs.Viewers;
using MovieShelfMini.WEB.Models.Viewers;

namespace MovieShelfMini.WEB.Controllers
{
    public class ViewerController:Controller
    {
        private readonly IViewerService _viewerService;
        private readonly IMapper _mapper;
        public ViewerController(IViewerService viewerService, IMapper mapper)
        {
            _viewerService = viewerService;
            _mapper = mapper;
        }

        public async Task<IActionResult> Index()
        {
            var model = new ViewersIndexViewModel
            {
                Viewers = await _viewerService.GetAll()
            };

            return View(model);
        }

        [HttpGet]
        public IActionResult Create()
        {
            var model = new ViewersCreateViewModel();
            return View(model);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(ViewersCreateViewModel model)
        {
            if (!ModelState.IsValid)
            {
                return View(model);
            }

            if (await _viewerService.ViewerExists(model.FullName))
            {
                ModelState.AddModelError(
                    string.Empty,
                    "Зрител с това име вече съществува.");
                return View(model);
            }

            var viewerDto = _mapper.Map<ViewersCreateDto>(model);
            await _viewerService.Create(viewerDto);

            return RedirectToAction(nameof(Index));
        }
    }
}

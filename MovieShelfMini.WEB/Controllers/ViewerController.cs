using Microsoft.AspNetCore.Mvc;
using MovieShelfMini.Services.Contracts;
using MovieShelfMini.WEB.Models.Viewers;

namespace MovieShelfMini.WEB.Controllers
{
    public class ViewerController:Controller
    {
        private readonly IViewerService _viewerService;

        public ViewerController(IViewerService viewerService)
        {
            _viewerService = viewerService;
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
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(string fullName)
        {
            if (string.IsNullOrWhiteSpace(fullName))
            {
                ModelState.AddModelError(nameof(fullName), "Пълното име на зрителя е задължително.");
                return View();
            }

            await _viewerService.Create(fullName.Trim());
            return RedirectToAction(nameof(Index));
        }
    }
}

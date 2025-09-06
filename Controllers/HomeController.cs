using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging;
using Parcial2.Services;
using System.Threading.Tasks;

namespace Parcial2.Controllers
{
    public class HomeController : Controller
    {
        private readonly ILogger<HomeController> _logger;
        private readonly YgoService _ygoService;

        public HomeController(ILogger<HomeController> logger, YgoService ygoService)
        {
            _logger = logger;
            _ygoService = ygoService;
        }

        [HttpGet]
        public async Task<IActionResult> Index(int limit = 12, int offset = 0)
        {
            var cards = await _ygoService.GetCardsAsync(limit, offset);
            ViewBag.TotalCards = _ygoService.TotalCount;
            ViewBag.Limit = limit;
            ViewBag.Offset = offset;
            return View(cards); // @model List<YgoCartas>
        }

        [HttpGet]
        public async Task<IActionResult> Details(int id, int limit = 12, int offset = 0)
        {
            if (id <= 0) return NotFound();
            var card = await _ygoService.GetCardDetailsAsync(id);
            if (card == null) return NotFound();

            ViewBag.Limit = limit;
            ViewBag.Offset = offset;
            return View(card); // @model YgoDetalles
        }
    }
}

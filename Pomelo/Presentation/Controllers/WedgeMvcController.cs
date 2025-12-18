using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Pomelo.Application.Dtos;
using Pomelo.Application.Services;

namespace Pomelo.Presentation.Controllers
{
    public class WedgeMvcController : Controller
    {
        private readonly IWedgeService _wedgeService;
        private readonly IPomeloService _pomeloService;
        private readonly IPickerService _pickerService;

        public WedgeMvcController(IWedgeService wedgeService, IPomeloService pomeloService, IPickerService pickerService)
        {
            _wedgeService = wedgeService;
            _pomeloService = pomeloService;
            _pickerService = pickerService;
        }

        // GET: /WedgeMvc
        public async Task<IActionResult> Index()
        {
            var wedges = await _wedgeService.GetAllWedgesAsync();
            return View(wedges);
        }

        public async Task<IActionResult> Create()
        {
            var pomelos = await _pomeloService.GetAllPomelosAsync();
            ViewBag.Pomelos = new SelectList(pomelos, "Id", "Name");

            var pickers = await _pickerService.GetAllPickersAsync();
            ViewBag.Pickers = new SelectList(pickers, "Id", "DisplayName");

            return View(new WedgeDto());
        }

        [HttpPost]
        public async Task<IActionResult> Create(WedgeDto dto)
        {
            if (!ModelState.IsValid)
            {
                var pomelos = await _pomeloService.GetAllPomelosAsync();
                ViewBag.Pomelos = new SelectList(pomelos, "Id", "Name");
                var pickers = await _pickerService.GetAllPickersAsync();
                ViewBag.Pickers = new SelectList(pickers, "Id", "DisplayName");
                return View(dto);
            }

            await _wedgeService.CreateWedgeAsync(dto);
            return RedirectToAction(nameof(Index));
        }
        public async Task<IActionResult> Edit(Guid id)
        {
            var wedgeDto = await _wedgeService.GetWedgeByIdAsync(id);
            if (wedgeDto == null)
                return NotFound();

            // Naplníme dropdowny (stejně jako v Create)
            var pomelos = await _pomeloService.GetAllPomelosAsync();
            ViewBag.Pomelos = new SelectList(pomelos, "Id", "Name", wedgeDto.PomeloId);

            var pickers = await _pickerService.GetAllPickersAsync();
            ViewBag.Pickers = new SelectList(pickers, "Id", "DisplayName", wedgeDto.PickerId);

            return View(wedgeDto);
        }

        // POST: /WedgeMvc/Edit/{id}
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(WedgeDto dto)
        {
            if (!ModelState.IsValid)
            {
                var pomelos = await _pomeloService.GetAllPomelosAsync();
                ViewBag.Pomelos = new SelectList(pomelos, "Id", "Name", dto.PomeloId);
                var pickers = await _pickerService.GetAllPickersAsync();
                ViewBag.Pickers = new SelectList(pickers, "Id", "DisplayName", dto.PickerId);
                return View(dto);
            }

            await _wedgeService.UpdateWedgeAsync(dto);
            return RedirectToAction(nameof(Index));
        }
        public async Task<IActionResult> Detail(Guid id)
        {
            var wedge = await _wedgeService.GetWedgeByIdAsync(id);
            if (wedge == null)
            {
                return NotFound();
            }

            // Pokud tvé WedgeDto neobsahuje název projektu, 
            // můžeš si ho vytáhnout přes PomeloService, aby byl v hlavičce.
            var project = await _pomeloService.GetPomeloByIdAsync(wedge.PomeloId);
            ViewBag.ProjectName = project?.Name ?? "Neznámý projekt";

            return View(wedge);
        }
    }
}

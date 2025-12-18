using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Pomelo.Application.Dtos;
using Pomelo.Application.Services;

namespace Pomelo.Presentation.Controllers
{
    public class PomeloMvcController : Controller
    {
        private readonly IPomeloService _pomeloService;
        private readonly IWedgeService _wedgeService;
        private readonly IPickerService _pickerService;

        public PomeloMvcController(IPomeloService pomeloService, IWedgeService wedgeService, IPickerService pickerService)
        {
            _pomeloService = pomeloService;
            _wedgeService = wedgeService;
            _pickerService = pickerService;
        }

        public async Task<IActionResult> Index()
        {
            var pomelos = await _pomeloService.GetAllPomelosAsync();
            return View(pomelos);
        }

        public async Task<IActionResult> Details(Guid id)
        {
            var project = await _pomeloService.GetPomeloByIdAsync(id);
            if (project == null)
                return NotFound();

            var wedges = await _wedgeService.GetWedgesByPomeloIdAsync(id);

            ViewBag.ProjectName = project.Name;
            ViewBag.ProjectDescription = project.Description;
            ViewBag.ProjectId = project.Id;
            ViewBag.ProjectMembers = project.Pickers;

            return View(wedges);
        }

        public IActionResult Create()
        {
            return View(new PomeloDto());
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(PomeloDto pomeloDto)
        {
            if (!ModelState.IsValid)
            {
                return View(pomeloDto);
            }

            await _pomeloService.CreatePomeloAsync(pomeloDto);
            return RedirectToAction(nameof(Index));
        }

        public async Task<IActionResult> Edit(Guid id)
        {
            var project = await _pomeloService.GetPomeloByIdAsync(id);
            if (project == null)
                return NotFound();

            return View(project);
        }
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(Guid id, PomeloDto dto)
        {
            if (id != dto.Id)
                return BadRequest();

            if (!ModelState.IsValid)
                return View(dto);

            await _pomeloService.UpdatePomeloAsync(dto);
            return RedirectToAction(nameof(Index));
        }
        [Authorize(Policy = "RequirePM")]
        public async Task<IActionResult> ManageTeam(Guid id)
        {
            var project = await _pomeloService.GetPomeloByIdAsync(id);
            if (project == null)
                return NotFound();

            // Potřebujeme seznam všech lidí v systému (použijeme PickerService)
            var allPickers = await _pickerService.GetAllPickersAsync(null, null, null);

            // IDčka lidí, kteří už na projektu jsou
            var assignedPickerIds = project.Pickers?.Select(p => p.Id).ToList() ?? new List<string>();

            ViewBag.ProjectName = project.Name;
            ViewBag.ProjectId = id;
            ViewBag.AssignedPickerIds = assignedPickerIds;

            return View(allPickers);
        }

        [HttpPost]
        [Authorize(Policy = "RequirePM")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> UpdateTeam(Guid pomeloId, string[] selectedPickerIds)
        {
            // Zavoláme novou metodu v servisu
            await _pomeloService.UpdateProjectTeamAsync(pomeloId, selectedPickerIds);

            return RedirectToAction(nameof(Details), new
            {
                id = pomeloId
            });
        }
    }
}

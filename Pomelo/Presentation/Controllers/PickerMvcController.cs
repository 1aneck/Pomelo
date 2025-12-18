using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Pomelo.Application.Dtos;
using Pomelo.Application.Services;
using Pomelo.Domain.Entities;

namespace Pomelo.Presentation.Controllers
{
    
    public class PickerMvcController : Controller
    {
        private readonly IPickerService _pickerService;

        public PickerMvcController(IPickerService pickerService)
        {
            _pickerService = pickerService;
        }

        public async Task<IActionResult> Index(string? prijmeni, string? email, ProjectRole? role)
        {
            var members = await _pickerService.GetAllPickersAsync(prijmeni, email, role);
            ViewBag.CurrentPrijmeni = prijmeni;
            ViewBag.CurrentEmail = email;
            ViewBag.CurrentRole = role;
            return View(members);
        }

        
        [HttpGet]
        public async Task<IActionResult> Edit(string id)
        {
            var picker = await _pickerService.GetPickerByIdAsync(id);
            if (picker == null)
                return NotFound();

            return View(picker);
        }

        [Authorize(Policy = "RequirePM")]
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(string id, PickerDto dto)
        {
            if (id != dto.Id)
                return BadRequest();

            if (ModelState.IsValid)
            {
                await _pickerService.UpdatePickerAsync(dto);
                return RedirectToAction(nameof(Index));
            }
            return View(dto);
        }
    }
}
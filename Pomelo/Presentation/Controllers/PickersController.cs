using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Pomelo.Application.Dtos;
using Pomelo.Application.Services;
using Pomelo.Domain.Entities;

namespace Pomelo.Presentation.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class PickersController : Controller
    {
        private readonly IPickerService _pickerService;

        public PickersController(IPickerService pickerService)
        {
            _pickerService = pickerService;
        }

        [HttpGet]
        public async Task<ActionResult<IEnumerable<PickerDto>>> GetPickers(
            [FromQuery] string? prijmeni,
            [FromQuery] string? email,
            [FromQuery] ProjectRole? role)
        {
            var pickers = await _pickerService.GetAllPickersAsync(prijmeni, email, role);
            return Ok(pickers);
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<PickerDto>> GetPicker(string id)
        {
            var picker = await _pickerService.GetPickerByIdAsync(id);
            if (picker == null)
                return NotFound();
            return Ok(picker);
        }

        //[Authorize(Policy = "RequirePM")]
        //[HttpPut("{id}")]
        //public async Task<IActionResult> PutPicker(string id, PickerDto pickerDto)
        //{
        //    if (id != pickerDto.Id)
        //        return BadRequest("ID nesouhlasí.");

        //    try
        //    {
        //        await _pickerService.UpdatePickerAsync(pickerDto);
        //        return NoContent();
        //    }
        //    catch (KeyNotFoundException)
        //    {
        //        return NotFound();
        //    }
        //}

        //[Authorize(Policy = "RequirePM")]
        //[HttpDelete("{id}")]
        //public async Task<IActionResult> DeletePicker(string id)
        //{
        //    var result = await _pickerService.DeletePickerAsync(id);
        //    if (!result)
        //        return NotFound();
        //    return NoContent();
        //}
    }
}

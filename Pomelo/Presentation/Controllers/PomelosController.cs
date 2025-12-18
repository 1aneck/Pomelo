using Microsoft.AspNetCore.Mvc;
using Pomelo.Application.Dtos;
using Pomelo.Application.Services;
using System.Net;

namespace Pomelo.Presentation.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class PomelosController : ControllerBase
    {
        private readonly IPomeloService _pomeloService;

        public PomelosController(IPomeloService pomeloService)
        {
            _pomeloService = pomeloService;
        }
        [HttpGet]
        [ProducesResponseType(typeof(IEnumerable<PomeloDto>), (int)HttpStatusCode.OK)]
        public async Task<ActionResult<IEnumerable<PomeloDto>>> GetPomelos()
        {
            var pomelos = await _pomeloService.GetAllPomelosAsync();
            return Ok(pomelos); // Vrací 200 OK
        }
        [HttpGet("{id}")]
        [ProducesResponseType(typeof(PomeloDto), (int)HttpStatusCode.OK)]
        [ProducesResponseType((int)HttpStatusCode.NotFound)]
        public async Task<ActionResult<PomeloDto>> GetPomelo(Guid id)
        {
            var pomelo = await _pomeloService.GetPomeloByIdAsync(id);

            if (pomelo == null)
            {
                return NotFound();
            }

            return Ok(pomelo);
        }
        [HttpPost]
        [ProducesResponseType(typeof(PomeloDto), (int)HttpStatusCode.Created)]
        [ProducesResponseType((int)HttpStatusCode.BadRequest)]
        public async Task<ActionResult<PomeloDto>> PostPomelo(PomeloDto pomeloDto)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            if (pomeloDto.Id != Guid.Empty)
            {
                pomeloDto.Id = Guid.Empty;
            }

            try
            {
                var createdPomelo = await _pomeloService.CreatePomeloAsync(pomeloDto);

                return CreatedAtAction(nameof(GetPomelo), new
                {
                    id = createdPomelo
                }, createdPomelo);
            }
            catch (Exception ex)
            {
                return StatusCode((int)HttpStatusCode.InternalServerError, ex.Message);
            }
        }
        [HttpPut("{id}")]
        [ProducesResponseType((int)HttpStatusCode.NoContent)]
        [ProducesResponseType((int)HttpStatusCode.BadRequest)]
        [ProducesResponseType((int)HttpStatusCode.NotFound)]
        public async Task<IActionResult> PutPomelo(Guid id, PomeloDto pomeloDto)
        {
            if (id != pomeloDto.Id)
            {
                return BadRequest("ID v URL se neshoduje s ID v těle požadavku.");
            }

            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            try
            {
                await _pomeloService.UpdatePomeloAsync(pomeloDto);
                return NoContent();
            }
            catch (KeyNotFoundException)
            {
                return NotFound();
            }
            catch (Exception)
            {
                return StatusCode((int)HttpStatusCode.InternalServerError);
            }
        }
        [HttpDelete("{id}")]
        [ProducesResponseType((int)HttpStatusCode.NoContent)]
        [ProducesResponseType((int)HttpStatusCode.NotFound)]
        public async Task<IActionResult> DeletePomelo(Guid id)
        {
            var result = await _pomeloService.DeletePomeloAsync(id);

            if (!result)
            {
                return NotFound();
            }

            return NoContent();
        }
    }
}

using Microsoft.AspNetCore.Mvc;
using Pomelo.Application.Dtos;
using Pomelo.Application.Services;
using System.Net;

namespace Pomelo.Presentation.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class WedgesController : ControllerBase
    {
        private readonly IWedgeService _wedgeService;

        public WedgesController(IWedgeService wedgeService)
        {
            _wedgeService = wedgeService;
        }
        // GET: api/wedges
        [HttpGet]
        public async Task<ActionResult<IEnumerable<WedgeDto>>> GetWedges()
        {
            var wedges = await _wedgeService.GetAllWedgesAsync();
            return Ok(wedges);
        }

        // GET: api/wedges/{id}
        [HttpGet("{id}")]
        public async Task<ActionResult<WedgeDto>> GetWedge(Guid id)
        {
            var wedge = await _wedgeService.GetWedgeByIdAsync(id);

            if (wedge == null)
            {
                return NotFound();
            }

            return Ok(wedge);
        }

        // GET: api/wedges/byPomelo/{pomeloId}
        [HttpGet("byPomelo/{pomeloId}")]
        public async Task<ActionResult<IEnumerable<WedgeDto>>> GetWedgesByPomelo(Guid pomeloId)
        {
            var wedges = await _wedgeService.GetWedgesByPomeloIdAsync(pomeloId);
            return Ok(wedges);
        }
        [HttpPost]
        public async Task<ActionResult<WedgeDto>> PostWedge(WedgeDto wedgeDto)
        {
            if (!ModelState.IsValid || wedgeDto.PomeloId == Guid.Empty)
            {
                return BadRequest(ModelState);
            }

            try
            {
                // 1. Vytvoříme úkol a získáme jeho nové ID
                var newId = await _wedgeService.CreateWedgeAsync(wedgeDto);

                // 2. Naplníme DTO tímto ID, aby klient věděl, co se vytvořilo
                wedgeDto.Id = newId;

                // 3. Vrátíme 201 Created s odkazem na detail
                return CreatedAtAction(nameof(GetWedge), new
                {
                    id = newId
                }, wedgeDto);
            }
            catch (KeyNotFoundException ex)
            {
                return BadRequest(ex.Message);
            }
            catch (Exception ex)
            {
                // Pro debugování je dobré vidět chybu v konzoli
                Console.WriteLine(ex.Message);
                return StatusCode(500, "Došlo k vnitřní chybě při ukládání.");
            }
        }
        [HttpPut("{id}")]
        public async Task<IActionResult> PutWedge(Guid id, WedgeDto wedgeDto)
        {
            if (id != wedgeDto.Id)
            {
                return BadRequest("ID v URL se neshoduje s ID v těle požadavku.");
            }

            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            try
            {
                await _wedgeService.UpdateWedgeAsync(wedgeDto);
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

        // DELETE: api/wedges/{id}
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteWedge(Guid id)
        {
            var result = await _wedgeService.DeleteWedgeAsync(id);

            if (!result)
            {
                return NotFound();
            }

            return NoContent();
        }
    }
}


using GemFlow.Core.Entities;
using GemFlow.Services.Gemstones;
using Microsoft.AspNetCore.Mvc;

namespace GemFlow.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class GemstoneController : ControllerBase
    {
        private readonly IGemstoneService _gemstoneService;

        public GemstoneController(IGemstoneService gemstoneService)
        {
            _gemstoneService = gemstoneService;
        }

        // GET: api/Gemstone
        [HttpGet]
        public async Task<ActionResult<List<Gemstone>>> GetAll()
        {
            var gemstones = await _gemstoneService.GetAllAsync();
            return Ok(gemstones);
        }

        // GET: api/Gemstone/5
        [HttpGet("{id:int}")]
        public async Task<ActionResult<Gemstone>> GetById(int id)
        {
            try
            {
                var gemstone = await _gemstoneService.GetByIdAsync(id);

                if (gemstone is null)
                    return NotFound(new { message = "Gemstone not found." });

                return Ok(gemstone);
            }
            catch (ArgumentException ex)
            {
                return BadRequest(new { message = ex.Message });
            }
        }

        // POST: api/Gemstone
        [HttpPost]
        public async Task<ActionResult<Gemstone>> Create(
            [FromBody] Gemstone gemstone)
        {
            try
            {
                var createdGemstone =
                    await _gemstoneService.CreateAsync(gemstone);

                return CreatedAtAction(
                    nameof(GetById),
                    new { id = createdGemstone.Id },
                    createdGemstone);
            }
            catch (ArgumentException ex)
            {
                return BadRequest(new { message = ex.Message });
            }
            catch (InvalidOperationException ex)
            {
                return Conflict(new { message = ex.Message });
            }
        }

        // PUT: api/Gemstone/5
        [HttpPut("{id:int}")]
        public async Task<IActionResult> Update(
            int id,
            [FromBody] Gemstone gemstone)
        {
            try
            {
                var updated =
                    await _gemstoneService.UpdateAsync(id, gemstone);

                if (!updated)
                    return NotFound(new { message = "Gemstone not found." });

                return NoContent();
            }
            catch (ArgumentException ex)
            {
                return BadRequest(new { message = ex.Message });
            }
            catch (InvalidOperationException ex)
            {
                return Conflict(new { message = ex.Message });
            }
        }

        // DELETE: api/Gemstone/5
        [HttpDelete("{id:int}")]
        public async Task<IActionResult> Delete(int id)
        {
            try
            {
                var deleted = await _gemstoneService.DeleteAsync(id);

                if (!deleted)
                    return NotFound(new { message = "Gemstone not found." });

                return NoContent();
            }
            catch (ArgumentException ex)
            {
                return BadRequest(new { message = ex.Message });
            }
        }
    }
}

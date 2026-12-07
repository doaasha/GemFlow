
using GemFlow.Core.Entities;
using GemFlow.Services.GemstoneBatches;
using Microsoft.AspNetCore.Mvc;

namespace GemFlow.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class GemstoneBatchController : ControllerBase
    {
        private readonly GemstoneBatchService _service;

        public GemstoneBatchController(GemstoneBatchService service)
        {
            _service = service;
        }

        // GET: api/GemstoneBatch
        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            var batches = await _service.GetAllAsync();
            return Ok(batches);
        }

        // GET: api/GemstoneBatch/5
        [HttpGet("{id:int}")]
        public async Task<IActionResult> GetById(int id)
        {
            var batch = await _service.GetByIdAsync(id);

            if (batch == null)
                return NotFound(new { message = "Batch not found." });

            return Ok(batch);
        }

        // POST: api/GemstoneBatch
        [HttpPost]
        public async Task<IActionResult> Create([FromBody] GemstoneBatch batch)
        {
            try
            {
                var createdBatch = await _service.AddAsync(batch);

                return CreatedAtAction(
                    nameof(GetById),
                    new { id = createdBatch.Id },
                    createdBatch
                );
            }
            catch (ArgumentException ex)
            {
                return BadRequest(new { message = ex.Message });
            }
        }

        // POST: api/GemstoneBatch/1/gemstones/3
        [HttpPost("{batchId:int}/gemstones/{gemstoneId:int}")]
        public async Task<IActionResult> AddGemstone(
            int batchId,
            int gemstoneId)
        {
            try
            {
                var batch = await _service.AddGemstoneAsync(
                    batchId,
                    gemstoneId);

                return Ok(batch);
            }
            catch (KeyNotFoundException ex)
            {
                return NotFound(new { message = ex.Message });
            }
            catch (ArgumentException ex)
            {
                return BadRequest(new { message = ex.Message });
            }
        }

        // DELETE: api/GemstoneBatch/1/gemstones/3
        [HttpDelete("{batchId:int}/gemstones/{gemstoneId:int}")]
        public async Task<IActionResult> RemoveGemstone(
            int batchId,
            int gemstoneId)
        {
            try
            {
                var batch = await _service.RemoveGemstoneAsync(
                    batchId,
                    gemstoneId);

                return Ok(batch);
            }
            catch (KeyNotFoundException ex)
            {
                return NotFound(new { message = ex.Message });
            }
            catch (ArgumentException ex)
            {
                return BadRequest(new { message = ex.Message });
            }
        }

        // DELETE: api/GemstoneBatch/1
        [HttpDelete("{id:int}")]
        public async Task<IActionResult> Delete(int id)
        {
            try
            {
                await _service.DeleteAsync(id);

                return NoContent();
            }
            catch (KeyNotFoundException ex)
            {
                return NotFound(new { message = ex.Message });
            }
        }
    }
}


using GemFlow.Core.Entities;
using GemFlow.Services.Inventory;
using Microsoft.AspNetCore.Mvc;

namespace GemFlow.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class InventoryTransactionController : ControllerBase
    {
        private readonly InventoryTransactionService _service;

        public InventoryTransactionController(
            InventoryTransactionService service)
        {
            _service = service;
        }

        // GET: api/InventoryTransaction
        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            var transactions = await _service.GetAllAsync();

            return Ok(transactions);
        }

        // GET: api/InventoryTransaction/5
        [HttpGet("{id:int}")]
        public async Task<IActionResult> GetById(int id)
        {
            var transaction = await _service.GetByIdAsync(id);

            if (transaction == null)
            {
                return NotFound(new
                {
                    message = "Transaction not found."
                });
            }

            return Ok(transaction);
        }

        // GET: api/InventoryTransaction/gemstone/5
        [HttpGet("gemstone/{gemstoneId:int}")]
        public async Task<IActionResult> GetByGemstoneId(int gemstoneId)
        {
            try
            {
                var transactions =
                    await _service.GetByGemstoneIdAsync(gemstoneId);

                return Ok(transactions);
            }
            catch (KeyNotFoundException ex)
            {
                return NotFound(new
                {
                    message = ex.Message
                });
            }
        }

        // GET: api/InventoryTransaction/gemstone/5/status
        [HttpGet("gemstone/{gemstoneId:int}/status")]
        public async Task<IActionResult> GetCurrentStockStatus(int gemstoneId)
        {
            try
            {
                var status =
                    await _service.GetCurrentStockStatusAsync(gemstoneId);

                return Ok(new
                {
                    gemstoneId = gemstoneId,
                    status = status
                });
            }
            catch (KeyNotFoundException ex)
            {
                return NotFound(new
                {
                    message = ex.Message
                });
            }
        }

        // POST: api/InventoryTransaction
        [HttpPost]
        public async Task<IActionResult> Create(
            [FromBody] InventoryTransaction transaction)
        {
            try
            {
                var createdTransaction =
                    await _service.AddAsync(transaction);

                return CreatedAtAction(
                    nameof(GetById),
                    new { id = createdTransaction.Id },
                    createdTransaction);
            }
            catch (KeyNotFoundException ex)
            {
                return NotFound(new
                {
                    message = ex.Message
                });
            }
            catch (ArgumentException ex)
            {
                return BadRequest(new
                {
                    message = ex.Message
                });
            }
        }
    }
}

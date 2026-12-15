using Microsoft.AspNetCore.Mvc;
using Retail.Order.Service.DTOs;
using Retail.Order.Service.Interfaces;

namespace Retail.Order.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class OrdersController : ControllerBase
    {
        private readonly IOrderService _service;

        public OrdersController(IOrderService service)
        {
            _service = service;
        }

        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            var result = await _service.GetAllAsync();

            return Ok(result);
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetById(int id)
        {
            var result = await _service.GetByIdAsync(id);

            if (result == null)
                return NotFound("Order not found.");

            return Ok(result);
        }

        [HttpPost]
        public async Task<IActionResult> Create(CreateOrderDto request)
        {
            try
            {
                var result = await _service.CreateAsync(request);

                return CreatedAtAction(
                    nameof(GetById),
                    new { id = result.OrderId },
                    result
                );
            }
            catch (ArgumentException ex)
            {
                return BadRequest(ex.Message);
            }
        }

        [HttpPut("{id}/status")]
        public async Task<IActionResult> UpdateStatus(int id, int statusId)
        {
            try
            {
                var result = await _service.UpdateStatusAsync(id, statusId);

                if (!result)
                    return NotFound("Order not found.");

                return Ok("Order status updated successfully.");
            }
            catch (ArgumentException ex)
            {
                return BadRequest(ex.Message);
            }
        }
    }
}
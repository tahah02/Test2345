using ChannelApp.DTOs;
using ChannelApp.Services;
using Microsoft.AspNetCore.Mvc;
using System.Threading;
using System.Threading.Tasks;

namespace ChannelApp.Controllers
{
    [ApiController]
    [Route("api/v1/orders")]
    public class OrdersController : ControllerBase
    {
        private readonly ICoffeeService _service;

        public OrdersController(ICoffeeService service)
        {
            _service = service;
        }

        [HttpPost]
        public async Task<ActionResult<OrderResponse>> PlaceOrder([FromBody] CreateOrderRequest request, CancellationToken cancellationToken)
        {
            var response = await _service.PlaceOrderAsync(request, cancellationToken);
            return CreatedAtAction(nameof(GetOrderByReference), new { orderReference = response.OrderReference }, response);
        }

        [HttpGet("{orderReference}")]
        public async Task<ActionResult<OrderResponse>> GetOrderByReference(string orderReference, CancellationToken cancellationToken)
        {
            var response = await _service.GetOrderByReferenceAsync(orderReference, cancellationToken);
            return Ok(response);
        }

        [HttpPatch("{id}/status")]
        public async Task<ActionResult<OrderResponse>> UpdateOrderStatus(int id, [FromBody] UpdateOrderStatusRequest request, CancellationToken cancellationToken)
        {
            var response = await _service.UpdateOrderStatusAsync(id, request, cancellationToken);
            return Ok(response);
        }
    }
}

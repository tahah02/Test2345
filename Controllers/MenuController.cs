using ChannelApp.DTOs;
using ChannelApp.Services;
using Microsoft.AspNetCore.Mvc;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;

namespace ChannelApp.Controllers
{
    [ApiController]
    [Route("api/v1/menu")]
    public class MenuController : ControllerBase
    {
        private readonly ICoffeeService _service;

        public MenuController(ICoffeeService service)
        {
            _service = service;
        }

        [HttpPost]
        public async Task<ActionResult<MenuItemResponse>> CreateMenuItem([FromBody] CreateMenuItemRequest request, CancellationToken cancellationToken)
        {
            var response = await _service.CreateMenuItemAsync(request, cancellationToken);
            return CreatedAtAction(nameof(GetMenuItems), new { id = response.Id }, response);
        }

        [HttpGet]
        public async Task<ActionResult<List<MenuItemResponse>>> GetMenuItems([FromQuery] string? category, CancellationToken cancellationToken)
        {
            var response = await _service.GetMenuItemsAsync(category, cancellationToken);
            return Ok(response);
        }
    }
}

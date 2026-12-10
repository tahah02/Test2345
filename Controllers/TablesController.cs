using ChannelApp.DTOs;
using ChannelApp.Services;
using Microsoft.AspNetCore.Mvc;
using System.Threading;
using System.Threading.Tasks;

namespace ChannelApp.Controllers
{
    [ApiController]
    [Route("api/v1/tables")]
    public class TablesController : ControllerBase
    {
        private readonly ICoffeeService _service;

        public TablesController(ICoffeeService service)
        {
            _service = service;
        }

        [HttpPost]
        public async Task<ActionResult<TableResponse>> RegisterTable([FromBody] CreateTableRequest request, CancellationToken cancellationToken)
        {
            var response = await _service.RegisterTableAsync(request, cancellationToken);
            return CreatedAtAction(nameof(GetTableByQrToken), new { qrCodeToken = response.QrCodeToken }, response);
        }

        [HttpGet("qr/{qrCodeToken}")]
        public async Task<ActionResult<TableResponse>> GetTableByQrToken(string qrCodeToken, CancellationToken cancellationToken)
        {
            var response = await _service.GetTableByQrTokenAsync(qrCodeToken, cancellationToken);
            return Ok(response);
        }
    }
}

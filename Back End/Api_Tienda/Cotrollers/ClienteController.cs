using Business.Services;
using Entities;
using Microsoft.AspNetCore.Mvc;

namespace ApiTienda.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class ClienteController : ControllerBase
    {
        private readonly ClienteService _service;
        public ClienteController(ClienteService service) => _service = service;

        [HttpGet]
        public async Task<IActionResult> GetAll() => Ok(await _service.GetAllAsync());

        [HttpGet("{id}")]
        public async Task<IActionResult> GetById(int id)
        {
            var c = await _service.GetByIdAsync(id);
            if (c == null) return NotFound();
            return Ok(c);
        }

        [HttpPost]
        public async Task<IActionResult> Create([FromBody] Cliente cliente)
        {
            var (success, message, id) = await _service.CreateAsync(cliente);
            if (success) return Ok(new { success, message, id });
            return BadRequest(new { success, message });
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> Update(int id, [FromBody] Cliente cliente)
        {
            cliente.IdCliente = id;
            var (success, message) = await _service.UpdateAsync(cliente);
            if (success) return Ok(new { success, message });
            return BadRequest(new { success, message });
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            var (success, message) = await _service.DeleteAsync(id);
            if (success) return Ok(new { success, message });
            return BadRequest(new { success, message });
        }
    }
}

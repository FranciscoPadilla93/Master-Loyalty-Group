using Business.Services;
using Entities;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace Api_Tienda.Cotrollers
{
    [Route("api/[controller]")]
    [ApiController]
    public class TiendaController : ControllerBase
    {
        private readonly TiendaService _service;

        public TiendaController(TiendaService service)
        {
            _service = service;
        }

        // GET: api/Tienda
        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            var tiendas = await _service.GetAllAsync();
            return Ok(tiendas);
        }

        // GET: api/Tienda/5
        [HttpGet("{id}")]
        public async Task<IActionResult> GetById(int id)
        {
            var tienda = await _service.GetByIdAsync(id);
            if (tienda == null) return NotFound();
            return Ok(tienda);
        }


        // POST: api/Tienda
        [HttpPost]
        public async Task<IActionResult> Create([FromBody] Tienda tienda)
        {
            var (success, message, id) = await _service.CreateAsync(tienda);
            if (success)
                return Ok(new { success, message, id });
            return BadRequest(new { success, message });
        }

        // PUT: api/Tienda/5
        [HttpPut("{id}")]
        public async Task<IActionResult> Update(int id, [FromBody] Tienda tienda)
        {
            if (tienda == null || id != tienda.IdTienda)
                return BadRequest(new { success = false, message = "Datos inválidos o ID no coincide" });

            var (success, message) = await _service.UpdateAsync(tienda);

            if (success)
                return Ok(new { success, message });

            return BadRequest(new { success, message });
        }

        // DELETE: api/Tienda/5
        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            var (success, message) = await _service.DeleteAsync(id);

            if (success)
                return Ok(new { success, message });

            return BadRequest(new { success, message });
        }
    }
}

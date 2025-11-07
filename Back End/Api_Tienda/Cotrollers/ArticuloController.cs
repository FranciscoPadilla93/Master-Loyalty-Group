using Business.Services;
using Entities;
using Microsoft.AspNetCore.Mvc;

namespace ApiTienda.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class ArticuloController : ControllerBase
    {
        private readonly ArticuloService _service;
        public ArticuloController(ArticuloService service) => _service = service;

        [HttpGet]
        public async Task<IActionResult> GetAll() => Ok(await _service.GetAllAsync());

        [HttpGet("{id}")]
        public async Task<IActionResult> GetById(int id)
        {
            var art = await _service.GetByIdAsync(id);
            if (art == null) return NotFound();
            return Ok(art);
        }


        [HttpPost]
        public async Task<IActionResult> Create([FromBody] Articulo articulo)
        {
            var (success, message, id) = await _service.CreateAsync(articulo);
            if (success) return Ok(new { success, message, id });
            return BadRequest(new { success, message });
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> Update(int id, [FromBody] Articulo articulo)
        {
            articulo.IdArticulo = id;
            var (success, message) = await _service.UpdateAsync(articulo);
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

        [HttpGet("GetByTienda/{idTienda}")]
        public async Task<IActionResult> GetByTienda(int idTienda)
        {
            var articulos = await _service.GetByTiendaAsync(idTienda);
            return Ok(articulos);
        }

    }
}

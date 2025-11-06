using Business.Services;
using Entities;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace Api_Tienda.Cotrollers
{
    [Route("api/[controller]")]
    [ApiController]
    public class CarritoController : ControllerBase
    {
        private readonly CarritoService _carritoService;

        public CarritoController(CarritoService carritoService)
        {
            _carritoService = carritoService;
        }

        // ✅ 1. Obtener carrito con detalle por cliente
        [HttpGet("GetByCliente/{idCliente}")]
        public async Task<IActionResult> GetByCliente(int idCliente)
        {
            try
            {
                var carrito = await _carritoService.ObtenerCarritoPorClienteAsync(idCliente);

                if (carrito == null)
                    return NotFound($"No se encontró un carrito activo para el cliente con ID {idCliente}.");

                return Ok(carrito);
            }
            catch (Exception ex)
            {
                return StatusCode(500, $"Error en el servidor: {ex.Message}");
            }
        }

        // ✅ 2. Agregar artículo al carrito
        [HttpPost("AgregarArticulo")]
        public async Task<IActionResult> AgregarArticulo([FromBody] CarritoDetalle request)
        {
            if (request == null)
                return BadRequest("Los datos del carrito son requeridos.");

            var (success, message) = await _carritoService.AgregarArticuloAsync(request.IdCliente, request.IdArticulo, request.Cantidad);

            if (success)
                return Ok(new { success, message });
            else
                return BadRequest(new { success, message });
        }

        // ✅ 3. Eliminar artículo del carrito
        [HttpDelete("EliminarArticulo/{idCarrito}/{idArticulo}")]
        public async Task<IActionResult> EliminarArticulo(int idCarrito, int idArticulo)
        {
            try
            {
                var (success, message) = await _carritoService.EliminarArticuloAsync(idCarrito, idArticulo);
                return Ok(new { success, message });
            }
            catch (Exception ex)
            {
                return StatusCode(500, $"Error: {ex.Message}");
            }
        }

        // ✅ 4. Eliminar carrito completo
        [HttpDelete("EliminarCarrito/{idCarrito}")]
        public async Task<IActionResult> EliminarCarrito(int idCarrito)
        {
            try
            {
                var (success, message) = await _carritoService.EliminarCarritoAsync(idCarrito);
                return Ok(new { success, message });
            }
            catch (Exception ex)
            {
                return StatusCode(500, $"Error: {ex.Message}");
            }
        }
    }
}

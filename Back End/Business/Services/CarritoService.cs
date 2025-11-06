using Data.Repositories;
using Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Business.Services
{
    public class CarritoService
    {
        private readonly CarritoRepository _carritoRepository;

        public CarritoService(CarritoRepository carritoRepository)
        {
            _carritoRepository = carritoRepository;
        }

        // ✅ Agregar artículo al carrito
        public async Task<(bool Success, string Message)> AgregarArticuloAsync(int idCliente, int idArticulo, int cantidad)
        {
            return await _carritoRepository.AgregarArticuloAsync(idCliente, idArticulo, cantidad);
        }

        // ✅ Eliminar artículo del carrito
        public async Task<(bool Success, string Message)> EliminarArticuloAsync(int idCarrito, int idArticulo)
        {
            return await _carritoRepository.EliminarArticuloAsync(idCarrito, idArticulo);
        }

        // ✅ Eliminar carrito completo
        public async Task<(bool Success, string Message)> EliminarCarritoAsync(int idCarrito)
        {
            return await _carritoRepository.EliminarCarritoAsync(idCarrito);
        }

        // ✅ Obtener carrito por cliente
        public async Task<Carrito?> ObtenerCarritoPorClienteAsync(int idCliente)
        {
            return await _carritoRepository.ObtenerCarritoPorClienteAsync(idCliente);
        }
    }
}

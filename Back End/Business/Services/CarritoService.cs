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

        public async Task<(bool Success, string Message)> AgregarArticuloAsync(int idCliente, int idArticulo, int cantidad)
        {
            return await _carritoRepository.AgregarArticuloAsync(idCliente, idArticulo, cantidad);
        }

        public async Task<(bool Success, string Message)> EliminarArticuloAsync(int idCarrito, int idArticulo)
        {
            return await _carritoRepository.EliminarArticuloAsync(idCarrito, idArticulo);
        }

        public async Task<(bool Success, string Message)> EliminarCarritoAsync(int idCarrito)
        {
            return await _carritoRepository.EliminarCarritoAsync(idCarrito);
        }
        public async Task<Carrito?> ObtenerCarritoPorClienteAsync(int idCliente)
        {
            return await _carritoRepository.ObtenerCarritoPorClienteAsync(idCliente);
        }
    }
}

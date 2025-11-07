using Data.Repositories;
using Entities;
using System.Collections.Generic;

namespace Business.Services
{
    public class ArticuloService
    {
        private readonly ArticuloRepository _repo;
        public ArticuloService(ArticuloRepository repo) => _repo = repo;

        public Task<IEnumerable<Articulo>> GetAllAsync() => _repo.GetAllAsync();
        public Task<Articulo?> GetByIdAsync(int id) => _repo.GetByIdAsync(id);
        public Task<(bool Success, string Message, int? Id)> CreateAsync(Articulo a) => _repo.CreateAsync(a);
        public Task<(bool Success, string Message)> UpdateAsync(Articulo a) => _repo.UpdateAsync(a);
        public Task<(bool Success, string Message)> DeleteAsync(int id) => _repo.DeleteAsync(id);

        public Task<IEnumerable<Articulo>> GetByTiendaAsync(int idTienda) => _repo.GetByTiendaAsync(idTienda);

    }
}

using Data.Repositories;
using Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Business.Services
{
    public class TiendaService
    {
        private readonly TiendaRepository _repository;
        public TiendaService(TiendaRepository repository) => _repository = repository;

        public async Task<List<Tienda>> GetAllAsync() => await _repository.GetAllAsync();

        public async Task<Tienda?> GetByIdAsync(int id) => await _repository.GetByIdAsync(id);

        public async Task<(bool Success, string Message, int? Id)> CreateAsync(Tienda tienda)
            => await _repository.CreateAsync(tienda);

        public async Task<(bool Success, string Message)> UpdateAsync(Tienda tienda)
            => await _repository.UpdateAsync(tienda);

        public async Task<(bool Success, string Message)> DeleteAsync(int id)
            => await _repository.DeleteAsync(id);
    }
}

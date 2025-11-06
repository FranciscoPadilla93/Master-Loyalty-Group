using System.Collections.Generic;
using System.Threading.Tasks;
using Data.Repositories;
using Entities;

namespace Business.Services
{
    public class ClienteService
    {
        private readonly ClienteRepository _repo;
        public ClienteService(ClienteRepository repo) => _repo = repo;

        public Task<IEnumerable<Cliente>> GetAllAsync() => _repo.GetAllAsync();
        public Task<Cliente?> GetByIdAsync(int id) => _repo.GetByIdAsync(id);
        public Task<(bool Success, string Message, int? Id)> CreateAsync(Cliente c) => _repo.CreateAsync(c);
        public Task<(bool Success, string Message)> UpdateAsync(Cliente c) => _repo.UpdateAsync(c);
        public Task<(bool Success, string Message)> DeleteAsync(int id) => _repo.DeleteAsync(id);
    }
}

using Data.Repositories;
using Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Business.Services
{
    public class AuthService
    {
        private readonly AuthRepository _authRepository;

        public AuthService(AuthRepository authRepository)
        {
            _authRepository = authRepository;
        }

        public async Task<LoginResponse> LoginAsync(string email, string password)
        {
            var cliente = await _authRepository.ObtenerClientePorCredencialesAsync(email, password);

            if (cliente == null)
            {
                return new LoginResponse
                {
                    Success = false,
                    Message = "Credenciales incorrectas o usuario no encontrado."
                };
            }

            return new LoginResponse
            {
                Success = true,
                Message = "Inicio de sesión exitoso.",
                Cliente = cliente
            };
        }
    }
}

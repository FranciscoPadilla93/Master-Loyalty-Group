using Entities;
using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Data.Repositories
{
    public class AuthRepository
    {
        private readonly Connection _connection;

        public AuthRepository(Connection connection)
        {
            _connection = connection;
        }

        public async Task<Cliente?> ObtenerClientePorCredencialesAsync(string email, string password)
        {
            using var con = _connection.GetConnection();
            using var cmd = new SqlCommand("stp_Get_ClienteByCredenciales", con);
            cmd.CommandType = CommandType.StoredProcedure;

            cmd.Parameters.AddWithValue("@Email", email);
            cmd.Parameters.AddWithValue("@Password", password);

            await con.OpenAsync();
            using var reader = await cmd.ExecuteReaderAsync();

            if (await reader.ReadAsync())
            {
                return new Cliente
                {
                    IdCliente = Convert.ToInt32(reader["IdCliente"]),
                    Nombre = reader["Nombre"].ToString(),
                    Email = reader["Email"].ToString(),
                    Password = reader["Password"].ToString()
                };
            }

            return null;
        }
        public async Task<LoginResponse> LoginAsync(string email, string password)
        {
            var response = new LoginResponse();

            using var con = _connection.GetConnection();
            using var cmd = new SqlCommand("stp_Auth_LoginCliente", con);
            cmd.CommandType = CommandType.StoredProcedure;

            cmd.Parameters.AddWithValue("@Email", email);
            cmd.Parameters.AddWithValue("@Password", password);

            await con.OpenAsync();
            using var reader = await cmd.ExecuteReaderAsync();

            if (reader.HasRows)
            {
                // Leemos los datos del cliente
                while (await reader.ReadAsync())
                {
                    response.Cliente = new Cliente
                    {
                        IdCliente = reader.GetInt32(0),
                        Nombre = reader.GetString(1),
                        Apellidos = reader.GetString(2),
                        Email = reader.GetString(3)
                    };
                }
            }

            if (await reader.NextResultAsync() && await reader.ReadAsync())
            {
                response.Success = reader.GetBoolean(0);
                response.Message = reader.GetString(1);
            }

            return response;
        }
    }
}

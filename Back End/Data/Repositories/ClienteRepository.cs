using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Threading.Tasks;
using Data;
using Entities;

namespace Data.Repositories
{
    public class ClienteRepository
    {
        private readonly Connection _connection;
        public ClienteRepository(Connection connection) => _connection = connection;

        public async Task<IEnumerable<Cliente>> GetAllAsync()
        {
            var list = new List<Cliente>();
            using var con = _connection.GetConnection();
            using var cmd = new SqlCommand("stp_Get_AllClientes", con) { CommandType = CommandType.StoredProcedure };
            await con.OpenAsync();
            using var reader = await cmd.ExecuteReaderAsync();
            while (await reader.ReadAsync())
            {
                list.Add(new Cliente
                {
                    IdCliente = Convert.ToInt32(reader["idCliente"]),
                    Nombre = reader["Nombre"]?.ToString() ?? string.Empty,
                    Apellidos = reader["Apellidos"]?.ToString() ?? string.Empty,
                    Email = reader["Email"]?.ToString() ?? string.Empty,
                    Password = reader["password"]?.ToString() ?? string.Empty,
                    Direccion = reader["Direccion"]?.ToString() ?? string.Empty,
                    Estatus = Convert.ToBoolean(reader["Estatus"])
                });
            }
            return list;
        }

        public async Task<Cliente?> GetByIdAsync(int id)
        {
            using var con = _connection.GetConnection();
            using var cmd = new SqlCommand("stp_Get_ClienteByID", con) { CommandType = CommandType.StoredProcedure };
            cmd.Parameters.AddWithValue("@idCliente", id);
            await con.OpenAsync();
            using var reader = await cmd.ExecuteReaderAsync();
            if (await reader.ReadAsync())
            {
                return new Cliente
                {
                    IdCliente = Convert.ToInt32(reader["idCliente"]),
                    Nombre = reader["Nombre"]?.ToString() ?? string.Empty,
                    Apellidos = reader["Apellidos"]?.ToString() ?? string.Empty,
                    Email = reader["Email"]?.ToString() ?? string.Empty,
                    Password = reader["Password"]?.ToString() ?? string.Empty,
                    Direccion = reader["Direccion"]?.ToString() ?? string.Empty,
                    Estatus = Convert.ToBoolean(reader["Estatus"])
                };
            }
            return null;
        }

        public async Task<(bool Success, string Message, int? Id)> CreateAsync(Cliente cliente)
        {
            using var con = _connection.GetConnection();
            using var cmd = new SqlCommand("stp_Set_CreateCliente", con) { CommandType = CommandType.StoredProcedure };

            cmd.Parameters.AddWithValue("@Nombre", cliente.Nombre ?? string.Empty);
            cmd.Parameters.AddWithValue("@Apellido", cliente.Apellidos ?? string.Empty);
            cmd.Parameters.AddWithValue("@Email", cliente.Email ?? string.Empty);
            cmd.Parameters.AddWithValue("@Password", cliente.Password ?? string.Empty);
            cmd.Parameters.AddWithValue("@Direccion", cliente.Direccion ?? string.Empty);
            cmd.Parameters.AddWithValue("@Estatus", cliente.Estatus);

            var idParam = new SqlParameter("@idCliente", SqlDbType.Int) { Direction = ParameterDirection.Output };
            var successParam = new SqlParameter("@Success", SqlDbType.Bit) { Direction = ParameterDirection.Output };
            var messageParam = new SqlParameter("@Message", SqlDbType.VarChar, 500) { Direction = ParameterDirection.Output };

            cmd.Parameters.Add(idParam);
            cmd.Parameters.Add(successParam);
            cmd.Parameters.Add(messageParam);

            await con.OpenAsync();
            await cmd.ExecuteNonQueryAsync();

            bool success = successParam.Value != DBNull.Value && Convert.ToBoolean(successParam.Value);
            string message = messageParam.Value != DBNull.Value ? messageParam.Value.ToString()! : string.Empty;
            int? newId = idParam.Value != DBNull.Value ? (int?)Convert.ToInt32(idParam.Value) : null;

            return (success, message, newId);
        }

        public async Task<(bool Success, string Message)> UpdateAsync(Cliente cliente)
        {
            using var con = _connection.GetConnection();
            using var cmd = new SqlCommand("stp_Set_UpdateCliente", con) { CommandType = CommandType.StoredProcedure };

            cmd.Parameters.AddWithValue("@idCliente", cliente.IdCliente);
            cmd.Parameters.AddWithValue("@Nombre", cliente.Nombre ?? string.Empty);
            cmd.Parameters.AddWithValue("@Apellido", cliente.Apellidos ?? string.Empty);
            cmd.Parameters.AddWithValue("@Email", cliente.Email ?? string.Empty);
            cmd.Parameters.AddWithValue("@Password", cliente.Password ?? string.Empty);
            cmd.Parameters.AddWithValue("@Direccion", cliente.Direccion ?? string.Empty);
            cmd.Parameters.AddWithValue("@Estatus", cliente.Estatus);

            var successParam = new SqlParameter("@Success", SqlDbType.Bit) { Direction = ParameterDirection.Output };
            var messageParam = new SqlParameter("@Message", SqlDbType.VarChar, 500) { Direction = ParameterDirection.Output };
            cmd.Parameters.Add(successParam);
            cmd.Parameters.Add(messageParam);

            await con.OpenAsync();
            await cmd.ExecuteNonQueryAsync();

            bool success = successParam.Value != DBNull.Value && Convert.ToBoolean(successParam.Value);
            string message = messageParam.Value != DBNull.Value ? messageParam.Value.ToString()! : string.Empty;

            return (success, message);
        }

        public async Task<(bool Success, string Message)> DeleteAsync(int id)
        {
            using var con = _connection.GetConnection();
            using var cmd = new SqlCommand("stp_Set_DeleteCliente", con) { CommandType = CommandType.StoredProcedure };
            cmd.Parameters.AddWithValue("@IdCliente", id);

            var successParam = new SqlParameter("@Success", SqlDbType.Bit) { Direction = ParameterDirection.Output };
            var messageParam = new SqlParameter("@Message", SqlDbType.VarChar, 500) { Direction = ParameterDirection.Output };
            cmd.Parameters.Add(successParam);
            cmd.Parameters.Add(messageParam);

            await con.OpenAsync();
            await cmd.ExecuteNonQueryAsync();

            bool success = successParam.Value != DBNull.Value && Convert.ToBoolean(successParam.Value);
            string message = messageParam.Value != DBNull.Value ? messageParam.Value.ToString()! : string.Empty;

            return (success, message);
        }
    }
}

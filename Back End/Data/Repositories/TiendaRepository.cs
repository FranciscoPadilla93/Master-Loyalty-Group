using Dapper;
using Entities;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Data.Repositories
{
    public class TiendaRepository
    {
        private readonly Connection _connection;

        public TiendaRepository(Connection connection)
        {
            _connection = connection;
        }


        public async Task<List<Tienda>> GetAllAsync()
        {
            var list = new List<Tienda>();
            using var con = _connection.GetConnection();
            using var cmd = new SqlCommand("stp_Get_AllStore", con) { CommandType = CommandType.StoredProcedure };

            await con.OpenAsync();
            using var reader = await cmd.ExecuteReaderAsync();
            while (await reader.ReadAsync())
            {
                list.Add(new Tienda
                {
                    IdTienda = Convert.ToInt32(reader["idTienda"]),
                    Nombre = reader["Sucursal"].ToString()!,
                    Direccion = reader["Direccion"].ToString()!,
                    Estatus = Convert.ToBoolean(reader["Estatus"])
                });
            }
            return list;
        }

        public async Task<Tienda?> GetByIdAsync(int id)
        {
            using var con = _connection.GetConnection();
            using var cmd = new SqlCommand("stp_Get_StoreByID", con) { CommandType = CommandType.StoredProcedure };
            cmd.Parameters.AddWithValue("@idTienda", id);
            await con.OpenAsync();
            using var reader = await cmd.ExecuteReaderAsync();
            if (await reader.ReadAsync())
            {
                return new Tienda
                {
                    IdTienda = Convert.ToInt32(reader["IdTienda"]),
                    Nombre = reader["Sucursal"].ToString()!,
                    Direccion = reader["Direccion"].ToString()!,
                    Estatus = Convert.ToBoolean(reader["Estatus"])
                };
            }
            return null;
        }

        public async Task<(bool Success, string Message, int? Id)> CreateAsync(Tienda tienda)
        {
            using (var con = _connection.GetConnection())
            {
                using var cmd = new SqlCommand("stp_Set_CreateStore", con)
                {
                    CommandType = CommandType.StoredProcedure
                };

                cmd.Parameters.AddWithValue("@Nombre", tienda.Nombre ?? string.Empty);
                cmd.Parameters.AddWithValue("@Direccion", tienda.Direccion ?? string.Empty);
                cmd.Parameters.AddWithValue("@Estatus", tienda.Estatus);

                var idParam = new SqlParameter("@idTienda", SqlDbType.Int) { Direction = ParameterDirection.Output };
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
        }

        public async Task<(bool Success, string Message)> UpdateAsync(Tienda tienda)
        {
            using (var con = _connection.GetConnection())
            {
                using (var cmd = new SqlCommand("stp_Set_UpdateStore", con))
                {
                    cmd.CommandType = CommandType.StoredProcedure;

                    cmd.Parameters.AddWithValue("@idTienda", tienda.IdTienda);
                    cmd.Parameters.AddWithValue("@Nombre", tienda.Nombre);
                    cmd.Parameters.AddWithValue("@Direccion", tienda.Direccion);
                    cmd.Parameters.AddWithValue("@Estatus", tienda.Estatus);

                    var successParam = new SqlParameter("@Success", SqlDbType.Bit)
                    {
                        Direction = ParameterDirection.Output
                    };
                    var messageParam = new SqlParameter("@Message", SqlDbType.VarChar, 500)
                    {
                        Direction = ParameterDirection.Output
                    };

                    cmd.Parameters.Add(successParam);
                    cmd.Parameters.Add(messageParam);

                    await con.OpenAsync();
                    await cmd.ExecuteNonQueryAsync();

                    bool success = Convert.ToBoolean(successParam.Value);
                    string message = messageParam.Value.ToString();

                    return (success, message);
                }
            }
        }

        public async Task<(bool Success, string Message)> DeleteAsync(int idTienda)
        {
            using (var con = _connection.GetConnection())
            {
                using (var cmd = new SqlCommand("stp_Set_DeleteStore", con))
                {
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.AddWithValue("@idTienda", idTienda);

                    var successParam = new SqlParameter("@Success", SqlDbType.Bit)
                    {
                        Direction = ParameterDirection.Output
                    };
                    var messageParam = new SqlParameter("@Message", SqlDbType.VarChar, 500)
                    {
                        Direction = ParameterDirection.Output
                    };

                    cmd.Parameters.Add(successParam);
                    cmd.Parameters.Add(messageParam);

                    await con.OpenAsync();
                    await cmd.ExecuteNonQueryAsync();

                    bool success = Convert.ToBoolean(successParam.Value);
                    string message = messageParam.Value.ToString();

                    return (success, message);
                }
            }
        }
    }
}

using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Threading.Tasks;
using Data;
using Entities;

namespace Data.Repositories
{
    public class ArticuloRepository
    {
        private readonly Connection _connection;
        public ArticuloRepository(Connection connection) => _connection = connection;

        public async Task<IEnumerable<Articulo>> GetAllAsync()
        {
            var list = new List<Articulo>();
            using var con = _connection.GetConnection();
            using var cmd = new SqlCommand("stp_Get_AllArticulos", con) { CommandType = CommandType.StoredProcedure };
            await con.OpenAsync();
            using var reader = await cmd.ExecuteReaderAsync();
            while (await reader.ReadAsync())
            {
                list.Add(new Articulo
                {
                    IdArticulo = Convert.ToInt32(reader["idArticulo"]),
                    IdTienda = Convert.ToInt32(reader["IdTienda"]),
                    Codigo = reader["Codigo"]?.ToString() ?? string.Empty,
                    Descripcion = reader["Descripcion"]?.ToString() ?? string.Empty,
                    Precio = Convert.ToDecimal(reader["Precio"]),
                    Stock = Convert.ToInt32(reader["Stock"]),
                    Estatus = Convert.ToBoolean(reader["Estatus"])
                });
            }
            return list;
        }

        public async Task<Articulo?> GetByIdAsync(int id)
        {
            using var con = _connection.GetConnection();
            using var cmd = new SqlCommand("stp_Get_ArticuloByID", con) { CommandType = CommandType.StoredProcedure };
            cmd.Parameters.AddWithValue("@idArticulo", id);
            await con.OpenAsync();
            using var reader = await cmd.ExecuteReaderAsync();
            if (await reader.ReadAsync())
            {
                return new Articulo
                {
                    IdArticulo = Convert.ToInt32(reader["IdArticulo"]),
                    IdTienda = Convert.ToInt32(reader["IdTienda"]),
                    Codigo = reader["Codigo"]?.ToString() ?? string.Empty,
                    Descripcion = reader["Descripcion"]?.ToString() ?? string.Empty,
                    Precio = Convert.ToDecimal(reader["Precio"]),
                    Stock = Convert.ToInt32(reader["Stock"]),
                    Estatus = Convert.ToBoolean(reader["Estatus"])
                };
            }
            return null;
        }

        public async Task<(bool Success, string Message, int? Id)> CreateAsync(Articulo articulo)
        {
            using var con = _connection.GetConnection();
            using var cmd = new SqlCommand("stp_Set_CreateArticulo", con) { CommandType = CommandType.StoredProcedure };

            cmd.Parameters.AddWithValue("@IdTienda", articulo.IdTienda);
            cmd.Parameters.AddWithValue("@Codigo", articulo.Codigo ?? string.Empty);
            cmd.Parameters.AddWithValue("@Descripcion", articulo.Descripcion ?? string.Empty);
            cmd.Parameters.AddWithValue("@Precio", articulo.Precio);
            cmd.Parameters.AddWithValue("@Stock", articulo.Stock);
            cmd.Parameters.AddWithValue("@Estatus", articulo.Estatus);

            var idParam = new SqlParameter("@idArticulo", SqlDbType.Int) { Direction = ParameterDirection.Output };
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

        public async Task<(bool Success, string Message)> UpdateAsync(Articulo articulo)
        {
            using var con = _connection.GetConnection();
            using var cmd = new SqlCommand("stp_Set_UpdateArticulo", con) { CommandType = CommandType.StoredProcedure };

            cmd.Parameters.AddWithValue("@IdArticulo", articulo.IdArticulo);
            cmd.Parameters.AddWithValue("@IdTienda", articulo.IdTienda);
            cmd.Parameters.AddWithValue("@Codigo", articulo.Codigo ?? string.Empty);
            cmd.Parameters.AddWithValue("@Descripcion", articulo.Descripcion ?? string.Empty);
            cmd.Parameters.AddWithValue("@Precio", articulo.Precio);
            cmd.Parameters.AddWithValue("@Stock", articulo.Stock);
            cmd.Parameters.AddWithValue("@Estatus", articulo.Estatus);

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
            using var cmd = new SqlCommand("stp_Set_DeleteArticulo", con) { CommandType = CommandType.StoredProcedure };
            cmd.Parameters.AddWithValue("@idArticulo", id);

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

        public async Task<IEnumerable<Articulo>> GetByTiendaAsync(int idTienda)
        {
            var list = new List<Articulo>();
            using var con = _connection.GetConnection();
            using var cmd = new SqlCommand("stp_Get_ArticulosByTienda", con)
            {
                CommandType = CommandType.StoredProcedure
            };

            cmd.Parameters.AddWithValue("@IdTienda", idTienda);

            await con.OpenAsync();
            using var reader = await cmd.ExecuteReaderAsync();

            while (await reader.ReadAsync())
            {
                list.Add(new Articulo
                {
                    IdArticulo = Convert.ToInt32(reader["IdArticulo"]),
                    IdTienda = Convert.ToInt32(reader["IdTienda"]),
                    Codigo = reader["Codigo"]?.ToString() ?? string.Empty,
                    Descripcion = reader["Descripcion"]?.ToString() ?? string.Empty,
                    Precio = Convert.ToDecimal(reader["Precio"]),
                    Stock = Convert.ToInt32(reader["Stock"]),
                    Estatus = Convert.ToBoolean(reader["Estatus"])
                });
            }

            return list;
        }

    }
}

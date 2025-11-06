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
    public class CarritoRepository
    {
        private readonly Connection _connection;

        public CarritoRepository(Connection connection)
        {
            _connection = connection;
        }

        public async Task<(bool Success, string Message)> AgregarArticuloAsync(int idCliente, int idArticulo, int cantidad)
        {
            using var con = _connection.GetConnection();
            using (var command = new SqlCommand("stp_Set_AgregarArticuloCarrito", con))
            {
                command.CommandType = CommandType.StoredProcedure;
                command.Parameters.AddWithValue("@IdCliente", idCliente);
                command.Parameters.AddWithValue("@IdArticulo", idArticulo);
                command.Parameters.AddWithValue("@Cantidad", cantidad);

                var successParam = new SqlParameter("@Success", SqlDbType.Bit) { Direction = ParameterDirection.Output };
                var messageParam = new SqlParameter("@Message", SqlDbType.VarChar, 500) { Direction = ParameterDirection.Output };

                command.Parameters.Add(successParam);
                command.Parameters.Add(messageParam);

                await con.OpenAsync();
                await command.ExecuteNonQueryAsync();

                bool success = (bool)successParam.Value;
                string message = messageParam.Value.ToString();

                return (success, message);
            }
        }

        public async Task<(bool Success, string Message)> EliminarArticuloAsync(int idCarrito, int idArticulo)
        {
            using (var con = _connection.GetConnection())
            {
                using (var cmd = new SqlCommand("stp_Set_DeleteArticuloCarrito", con))
                {
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.AddWithValue("@idCarrito", idCarrito);
                    cmd.Parameters.AddWithValue("@idArticulo", idArticulo);

                    var successParam = new SqlParameter("@Success", SqlDbType.Bit)
                    {
                        Direction = ParameterDirection.Output
                    };
                    cmd.Parameters.Add(successParam);

                    var messageParam = new SqlParameter("@Message", SqlDbType.VarChar, 500)
                    {
                        Direction = ParameterDirection.Output
                    };
                    cmd.Parameters.Add(messageParam);

                    await con.OpenAsync();
                    await cmd.ExecuteNonQueryAsync();

                    return (Convert.ToBoolean(successParam.Value), messageParam.Value.ToString());
                }
            }
        }

        // 🔴 Eliminar carrito completo
        public async Task<(bool Success, string Message)> EliminarCarritoAsync(int idCarrito)
        {
            using (var con = _connection.GetConnection())
            {
                using (var cmd = new SqlCommand("stp_Set_DeleteCarrito", con))
                {
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.AddWithValue("@idCarrito", idCarrito);

                    var successParam = new SqlParameter("@Success", SqlDbType.Bit)
                    {
                        Direction = ParameterDirection.Output
                    };
                    cmd.Parameters.Add(successParam);

                    var messageParam = new SqlParameter("@Message", SqlDbType.VarChar, 500)
                    {
                        Direction = ParameterDirection.Output
                    };
                    cmd.Parameters.Add(messageParam);

                    await con.OpenAsync();
                    await cmd.ExecuteNonQueryAsync();

                    return (Convert.ToBoolean(successParam.Value), messageParam.Value.ToString());
                }
            }
        }

        public async Task<Carrito?> GetCarritoByClienteAsync(int idCliente)
        {
            using (var con = _connection.GetConnection())
            {
                using (var cmd = new SqlCommand("stp_Get_CarritoByCliente", con))
                {
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.AddWithValue("@idCliente", idCliente);

                    await con.OpenAsync();
                    using (var reader = await cmd.ExecuteReaderAsync())
                    {
                        Carrito carrito = null!;
                        List<CarritoDetalle> detalles = new();

                        while (await reader.ReadAsync())
                        {
                            if (carrito == null)
                            {
                                carrito = new Carrito
                                {
                                    IdCarrito = reader.GetInt32(reader.GetOrdinal("idCarrito")),
                                    IdCliente = reader.GetInt32(reader.GetOrdinal("idCliente")),
                                    Total = reader.GetDecimal(reader.GetOrdinal("Total")),
                                    FechaAdd = reader.GetDateTime(reader.GetOrdinal("fechaAdd")),
                                    FechaMod = reader.IsDBNull(reader.GetOrdinal("fechaMod")) ? null : reader.GetDateTime(reader.GetOrdinal("fechaMod")),
                                    Estatus = reader.GetBoolean(reader.GetOrdinal("Estatus"))
                                };
                            }

                            if (!reader.IsDBNull(reader.GetOrdinal("idArticulo")))
                            {
                                detalles.Add(new CarritoDetalle
                                {
                                    IdDetalle = reader.GetInt32(reader.GetOrdinal("idDetalle")),
                                    IdCarrito = reader.GetInt32(reader.GetOrdinal("idCarrito")),
                                    IdArticulo = reader.GetInt32(reader.GetOrdinal("idArticulo")),
                                    Cantidad = reader.GetInt32(reader.GetOrdinal("cantidad")),
                                    Subtotal = reader.GetDecimal(reader.GetOrdinal("Subtotal")),
                                    ArticuloNombre = reader.GetString(reader.GetOrdinal("ArticuloNombre"))
                                });
                            }
                        }

                        if (carrito != null)
                            carrito.Detalles = detalles;

                        return carrito;
                    }
                }
            }
        }
        public async Task<Carrito?> ObtenerCarritoPorClienteAsync(int idCliente)
        {
            using (var con = _connection.GetConnection())
            using (var cmd = new SqlCommand("stp_Get_CarritoByCliente", con))
            {
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@IdCliente", idCliente);

                await con.OpenAsync();

                using (var reader = await cmd.ExecuteReaderAsync())
                {
                    Carrito? carrito = null;

                    if (await reader.ReadAsync())
                    {
                        carrito = new Carrito
                        {
                            IdCarrito = Convert.ToInt32(reader["idCarrito"]),
                            IdCliente = Convert.ToInt32(reader["idCliente"]),
                            Total = Convert.ToDecimal(reader["Total"]),
                            FechaAdd = Convert.ToDateTime(reader["fechaAdd"]),
                            FechaMod = reader["fechaMod"] == DBNull.Value ? null : Convert.ToDateTime(reader["fechaMod"]),
                            Estatus = Convert.ToBoolean(reader["Estatus"])
                        };
                    }

                    if (await reader.NextResultAsync() && carrito != null)
                    {
                        while (await reader.ReadAsync())
                        {
                            carrito.Detalles.Add(new CarritoDetalle
                            {
                                IdDetalle = Convert.ToInt32(reader["id"]),
                                IdCarrito = Convert.ToInt32(reader["idCarrito"]),
                                IdArticulo = Convert.ToInt32(reader["idArticulo"]),
                                ArticuloNombre = reader["ArticuloNombre"].ToString() ?? string.Empty,
                                Cantidad = Convert.ToInt32(reader["cantidad"]),
                                Subtotal = Convert.ToDecimal(reader["Subtotal"])
                            });
                        }
                    }

                    return carrito;
                }
            }
        }

    }
}

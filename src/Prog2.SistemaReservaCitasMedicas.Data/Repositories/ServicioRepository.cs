using Prog2.SistemaReservaCitasMedicas.Core;
using Prog2.SistemaReservaCitasMedicas.Data.Interfaces;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Prog2.SistemaReservaCitasMedicas.Data.Repositories
{
    public class ServicioRepository : IServicioRepository
    {
        private readonly ConexionBD _conexionBD;

        public ServicioRepository()
        {
            _conexionBD = new ConexionBD();
        }

        public void Insertar(Servicio servicio)
        {
            using (SqlConnection con = _conexionBD.ObtenerConexion())
            using (SqlCommand cmd = new SqlCommand("sp_Servicios_CRUD", con))
            {
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.Add("@Accion", SqlDbType.NVarChar, 20).Value =
                    "INSERT";
                cmd.Parameters.Add("@Nombre", SqlDbType.NVarChar, 100).Value =
                    servicio.Nombre;
                cmd.Parameters.Add("@Descripcion", SqlDbType.NVarChar, 250).Value =
                    string.IsNullOrWhiteSpace(servicio.Descripcion)
                        ? (object)DBNull.Value
                        : servicio.Descripcion;
                cmd.Parameters.Add("@Precio", SqlDbType.Decimal).Value =
                    servicio.Precio;
                cmd.Parameters.Add("@Duracion", SqlDbType.Int).Value =
                    servicio.Duracion;
                cmd.Parameters.Add("@Estado", SqlDbType.Bit).Value =
                    servicio.Estado;

                con.Open();
                cmd.ExecuteNonQuery();
            }
        }

        public void Actualizar(Servicio servicio)
        {
            using (SqlConnection con = _conexionBD.ObtenerConexion())
            using (SqlCommand cmd = new SqlCommand("sp_Servicios_CRUD", con))
            {
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.Add("@Accion", SqlDbType.NVarChar, 20).Value =
                    "UPDATE";
                cmd.Parameters.Add("@IdServicio", SqlDbType.Int).Value =
                    servicio.IdServicio;
                cmd.Parameters.Add("@Nombre", SqlDbType.NVarChar, 100).Value =
                    servicio.Nombre;
                cmd.Parameters.Add("@Descripcion", SqlDbType.NVarChar, 250).Value =
                    string.IsNullOrWhiteSpace(servicio.Descripcion)
                        ? (object)DBNull.Value
                        : servicio.Descripcion;
                cmd.Parameters.Add("@Precio", SqlDbType.Decimal).Value =
                    servicio.Precio;
                cmd.Parameters.Add("@Duracion", SqlDbType.Int).Value =
                    servicio.Duracion;
                cmd.Parameters.Add("@Estado", SqlDbType.Bit).Value =
                    servicio.Estado;

                con.Open();
                cmd.ExecuteNonQuery();
            }
        }

        public void CambiarEstado(int idServicio, bool estado)
        {
            using (SqlConnection con = _conexionBD.ObtenerConexion())
            using (SqlCommand cmd = new SqlCommand("sp_Servicios_CRUD", con))
            {
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.Add("@Accion", SqlDbType.NVarChar, 20).Value =
                    "CAMBIAR_ESTADO";
                cmd.Parameters.Add("@IdServicio", SqlDbType.Int).Value =
                    idServicio;
                cmd.Parameters.Add("@Estado", SqlDbType.Bit).Value = estado;

                con.Open();
                cmd.ExecuteNonQuery();
            }
        }

        public List<Servicio> ListarTodos()
        {
            return EjecutarConsultaServicios("SELECT");
        }

        public List<Servicio> ListarActivos()
        {
            return EjecutarConsultaServicios("SELECT_ACTIVOS");
        }

        private List<Servicio> EjecutarConsultaServicios(string accion)
        {
            var lista = new List<Servicio>();

            using (SqlConnection con = _conexionBD.ObtenerConexion())
            using (SqlCommand cmd = new SqlCommand("sp_Servicios_CRUD", con))
            {
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.Add("@Accion", SqlDbType.NVarChar, 20).Value =
                    accion;

                con.Open();
                using (SqlDataReader reader = cmd.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        lista.Add(new Servicio
                        {
                            IdServicio = Convert.ToInt32(reader["IdServicio"]),
                            Nombre = reader["Nombre"].ToString(),
                            Descripcion = reader["Descripcion"] == DBNull.Value
                                ? string.Empty
                                : reader["Descripcion"].ToString(),
                            Precio = Convert.ToDecimal(reader["Precio"]),
                            Duracion = Convert.ToInt32(reader["Duracion"]),
                            Estado = Convert.ToBoolean(reader["Estado"])
                        });
                    }
                }
            }
            return lista;
        }
    }
}

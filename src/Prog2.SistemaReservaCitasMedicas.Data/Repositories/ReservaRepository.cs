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
    public class ReservaRepository : IReservaRepository
    {
        private readonly ConexionBD _conexionBD;

        public ReservaRepository()
        {
            _conexionBD = new ConexionBD();
        }

        public void Registrar(int idUsuario, int idServicio, DateTime fechaHora)
        {
            using (SqlConnection con = _conexionBD.ObtenerConexion())
            using (SqlCommand cmd = new SqlCommand("sp_RegistrarReserva", con))
            {
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.Add("@IdUsuario", SqlDbType.Int).Value = idUsuario;
                cmd.Parameters.Add("@IdServicio", SqlDbType.Int).Value =
                    idServicio;
                cmd.Parameters.Add("@FechaHora", SqlDbType.DateTime).Value =
                    fechaHora;

                con.Open();
                cmd.ExecuteNonQuery();
            }
        }

        public void Modificar(
            int idReserva, DateTime? nuevaFechaHora, string nuevoEstado)
        {
            using (SqlConnection con = _conexionBD.ObtenerConexion())
            using (SqlCommand cmd = new SqlCommand("sp_ModificarReserva", con))
            {
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.Add("@IdReserva", SqlDbType.Int).Value = idReserva;
                cmd.Parameters.Add("@NuevaFechaHora", SqlDbType.DateTime).Value =
                    (object)nuevaFechaHora ?? DBNull.Value;
                cmd.Parameters.Add("@NuevoEstado", SqlDbType.NVarChar, 20).Value =
                    nuevoEstado;

                con.Open();
                cmd.ExecuteNonQuery();
            }
        }

        public List<Reserva> ObtenerReporte(
            int? idUsuario,
            DateTime? fechaInicio,
            DateTime? fechaFin,
            string estado)
        {
            var lista = new List<Reserva>();

            using (SqlConnection con = _conexionBD.ObtenerConexion())
            using (SqlCommand cmd = new SqlCommand("sp_ReporteReservas", con))
            {
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.Add("@IdUsuario", SqlDbType.Int).Value =
                    (object)idUsuario ?? DBNull.Value;
                cmd.Parameters.Add("@FechaInicio", SqlDbType.DateTime).Value =
                    (object)fechaInicio ?? DBNull.Value;
                cmd.Parameters.Add("@FechaFin", SqlDbType.DateTime).Value =
                    (object)fechaFin ?? DBNull.Value;
                cmd.Parameters.Add("@Estado", SqlDbType.NVarChar, 20).Value =
                    string.IsNullOrWhiteSpace(estado) || estado == "Todos"
                        ? (object)DBNull.Value
                        : estado;

                con.Open();
                using (SqlDataReader reader = cmd.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        var reserva = new Reserva
                        {
                            IdReserva = Convert.ToInt32(reader["IdReserva"]),
                            FechaHora = Convert.ToDateTime(reader["FechaHora"]),
                            Estado = reader["Estado"].ToString()
                        };

                        if (TieneColumna(reader, "IdUsuario"))
                            reserva.IdUsuario =
                                Convert.ToInt32(reader["IdUsuario"]);

                        if (TieneColumna(reader, "IdServicio"))
                            reserva.IdServicio =
                                Convert.ToInt32(reader["IdServicio"]);

                        if (TieneColumna(reader, "Paciente"))
                            reserva.NombrePaciente =
                                reader["Paciente"].ToString();
                        else if (TieneColumna(reader, "NombrePaciente"))
                            reserva.NombrePaciente =
                                reader["NombrePaciente"].ToString();

                        if (TieneColumna(reader, "Correo"))
                            reserva.CorreoPaciente =
                                reader["Correo"].ToString();

                        if (TieneColumna(reader, "Servicio"))
                            reserva.NombreServicio =
                                reader["Servicio"].ToString();
                        else if (TieneColumna(reader, "NombreServicio"))
                            reserva.NombreServicio =
                                reader["NombreServicio"].ToString();

                        if (TieneColumna(reader, "Duración"))
                            reserva.DuracionMinutos =
                                Convert.ToInt32(reader["Duración"]);
                        else if (TieneColumna(reader, "Duracion"))
                            reserva.DuracionMinutos =
                                Convert.ToInt32(reader["Duracion"]);

                        if (TieneColumna(reader, "Precio"))
                            reserva.PrecioServicio =
                                Convert.ToDecimal(reader["Precio"]);

                        lista.Add(reserva);
                    }
                }
            }
            return lista;
        }

        private static bool TieneColumna(IDataRecord reader, string columna)
        {
            for (int i = 0; i < reader.FieldCount; i++)
            {
                if (reader.GetName(i).Equals(
                    columna, StringComparison.OrdinalIgnoreCase))
                {
                    return true;
                }
            }
            return false;
        }
    }
}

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
    public class UsuarioRepository : IUsuarioRepository
    {
        private readonly ConexionBD _conexionBD;

        public UsuarioRepository()
        {
            _conexionBD = new ConexionBD();
        }

        public Usuario Login(string correo, string contrasenaHash)
        {
            using (SqlConnection con = _conexionBD.ObtenerConexion())
            using (SqlCommand cmd = new SqlCommand("sp_LoginUsuario", con))
            {
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.Add("@Correo", SqlDbType.NVarChar, 120).Value =
                    correo;
                cmd.Parameters.Add("@Contraseña", SqlDbType.NVarChar, 256).Value =
                    contrasenaHash;

                con.Open();
                using (SqlDataReader reader = cmd.ExecuteReader())
                {
                    if (reader.Read())
                    {
                        return MapearUsuario(reader);
                    }
                }
            }
            return null;
        }

        public void Insertar(Usuario usuario)
        {
            using (SqlConnection con = _conexionBD.ObtenerConexion())
            using (SqlCommand cmd = new SqlCommand("sp_Usuarios_CRUD", con))
            {
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.Add("@Accion", SqlDbType.NVarChar, 20).Value =
                    "INSERT";
                cmd.Parameters.Add("@Nombre", SqlDbType.NVarChar, 100).Value =
                    usuario.Nombre;
                cmd.Parameters.Add("@Correo", SqlDbType.NVarChar, 120).Value =
                    usuario.Correo;
                cmd.Parameters.Add("@Contraseña", SqlDbType.NVarChar, 256).Value =
                    usuario.Contrasena;
                cmd.Parameters.Add("@Rol", SqlDbType.NVarChar, 20).Value =
                    usuario.Rol;
                cmd.Parameters.Add("@Estado", SqlDbType.Bit).Value =
                    usuario.Estado;

                con.Open();
                cmd.ExecuteNonQuery();
            }
        }

        public void Actualizar(Usuario usuario)
        {
            using (SqlConnection con = _conexionBD.ObtenerConexion())
            using (SqlCommand cmd = new SqlCommand("sp_Usuarios_CRUD", con))
            {
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.Add("@Accion", SqlDbType.NVarChar, 20).Value =
                    "UPDATE";
                cmd.Parameters.Add("@IdUsuario", SqlDbType.Int).Value =
                    usuario.IdUsuario;
                cmd.Parameters.Add("@Nombre", SqlDbType.NVarChar, 100).Value =
                    usuario.Nombre;
                cmd.Parameters.Add("@Correo", SqlDbType.NVarChar, 120).Value =
                    usuario.Correo;
                cmd.Parameters.Add("@Contraseña", SqlDbType.NVarChar, 256).Value =
                    string.IsNullOrWhiteSpace(usuario.Contrasena)
                        ? (object)DBNull.Value
                        : usuario.Contrasena;
                cmd.Parameters.Add("@Rol", SqlDbType.NVarChar, 20).Value =
                    usuario.Rol;
                cmd.Parameters.Add("@Estado", SqlDbType.Bit).Value =
                    usuario.Estado;

                con.Open();
                cmd.ExecuteNonQuery();
            }
        }

        public void CambiarEstado(int idUsuario, bool estado)
        {
            using (SqlConnection con = _conexionBD.ObtenerConexion())
            using (SqlCommand cmd = new SqlCommand("sp_Usuarios_CRUD", con))
            {
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.Add("@Accion", SqlDbType.NVarChar, 20).Value =
                    "CAMBIAR_ESTADO";
                cmd.Parameters.Add("@IdUsuario", SqlDbType.Int).Value =
                    idUsuario;
                cmd.Parameters.Add("@Estado", SqlDbType.Bit).Value = estado;

                con.Open();
                cmd.ExecuteNonQuery();
            }
        }

        public List<Usuario> ListarTodos()
        {
            return EjecutarConsultaUsuarios("SELECT");
        }

        public List<Usuario> ListarClientesActivos()
        {
            return EjecutarConsultaUsuarios("SELECT_CLIENTES");
        }

        private List<Usuario> EjecutarConsultaUsuarios(string accion)
        {
            var lista = new List<Usuario>();

            using (SqlConnection con = _conexionBD.ObtenerConexion())
            using (SqlCommand cmd = new SqlCommand("sp_Usuarios_CRUD", con))
            {
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.Add("@Accion", SqlDbType.NVarChar, 20).Value =
                    accion;

                con.Open();
                using (SqlDataReader reader = cmd.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        lista.Add(MapearUsuario(reader));
                    }
                }
            }
            return lista;
        }

        private static Usuario MapearUsuario(SqlDataReader reader)
        {
            return new Usuario
            {
                IdUsuario = Convert.ToInt32(reader["IdUsuario"]),
                Nombre = reader["Nombre"].ToString(),
                Correo = reader["Correo"].ToString(),
                Rol = reader["Rol"].ToString(),
                Estado = Convert.ToBoolean(reader["Estado"])
            };
        }
    }
}

using Prog2.SistemaReservaCitasMedicas.Business.Helpers;
using Prog2.SistemaReservaCitasMedicas.Core;
using Prog2.SistemaReservaCitasMedicas.Data.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Prog2.SistemaReservaCitasMedicas.Business
{
    public class UsuarioService
    {
        private readonly IUsuarioRepository _usuarioRepository;

        public UsuarioService()
        {
            _usuarioRepository = RepositoryFactory.CrearUsuarioRepository();
        }

        public Usuario IniciarSesion(string correo, string contrasena)
        {
            if (string.IsNullOrWhiteSpace(correo) ||
                string.IsNullOrWhiteSpace(contrasena))
            {
                throw new ArgumentException(
                    "Debe ingresar correo y contraseña.");
            }

            string hash = SeguridadHelper.ConvertirASha256(contrasena.Trim());
            return _usuarioRepository.Login(correo.Trim(), hash);
        }

        public void RegistrarPaciente(
            string nombre, string correo, string contrasena)
        {
            ValidarDatosBasicos(nombre, correo);

            if (string.IsNullOrWhiteSpace(contrasena) ||
                contrasena.Trim().Length < 6)
            {
                throw new ArgumentException(
                    "La contraseña debe tener al menos 6 caracteres.");
            }

            var nuevoPaciente = new Usuario
            {
                Nombre = nombre.Trim(),
                Correo = correo.Trim(),
                Contrasena = SeguridadHelper.ConvertirASha256(
                    contrasena.Trim()),
                Rol = "Cliente",
                Estado = true
            };

            _usuarioRepository.Insertar(nuevoPaciente);
        }

        public void GuardarUsuario(Usuario usuario, string contrasenaPlana)
        {
            if (usuario == null)
                throw new ArgumentNullException(nameof(usuario));

            ValidarDatosBasicos(usuario.Nombre, usuario.Correo);

            if (string.IsNullOrWhiteSpace(usuario.Rol))
                throw new ArgumentException("Seleccione un rol válido.");

            usuario.Nombre = usuario.Nombre.Trim();
            usuario.Correo = usuario.Correo.Trim();

            if (usuario.IdUsuario == 0)
            {
                if (string.IsNullOrWhiteSpace(contrasenaPlana) ||
                    contrasenaPlana.Trim().Length < 6)
                {
                    throw new ArgumentException(
                        "La contraseña inicial debe tener al menos 6 caracteres.");
                }

                usuario.Contrasena = SeguridadHelper.ConvertirASha256(
                    contrasenaPlana.Trim());
                _usuarioRepository.Insertar(usuario);
            }
            else
            {
                usuario.Contrasena = string.IsNullOrWhiteSpace(contrasenaPlana)
                    ? null
                    : SeguridadHelper.ConvertirASha256(contrasenaPlana.Trim());

                _usuarioRepository.Actualizar(usuario);
            }
        }

        public void CambiarEstado(int idUsuario, bool nuevoEstado)
        {
            if (!nuevoEstado &&
                SesionActual.Instancia.HaySesionActiva &&
                SesionActual.Instancia.UsuarioActivo.IdUsuario == idUsuario)
            {
                throw new InvalidOperationException(
                    "No puede desactivar su propio usuario mientras tiene la sesión abierta.");
            }

            _usuarioRepository.CambiarEstado(idUsuario, nuevoEstado);
        }

        public List<Usuario> ListarTodos()
        {
            return _usuarioRepository.ListarTodos();
        }

        public List<Usuario> ListarClientesActivos()
        {
            return _usuarioRepository.ListarClientesActivos();
        }

        private static void ValidarDatosBasicos(string nombre, string correo)
        {
            if (string.IsNullOrWhiteSpace(nombre))
                throw new ArgumentException("El nombre es obligatorio.");

            if (string.IsNullOrWhiteSpace(correo) ||
                !correo.Contains("@") ||
                !correo.Contains("."))
            {
                throw new ArgumentException(
                    "Ingrese un correo electrónico válido.");
            }
        }
    }
}

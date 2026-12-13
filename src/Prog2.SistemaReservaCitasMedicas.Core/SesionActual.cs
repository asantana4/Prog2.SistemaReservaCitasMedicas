using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Prog2.SistemaReservaCitasMedicas.Core
{
    public class SesionActual
    {
        private static SesionActual _instancia;
        public static SesionActual Instancia =>
            _instancia ?? (_instancia = new SesionActual());

        public Usuario UsuarioActivo { get; private set; }

        public bool HaySesionActiva => UsuarioActivo != null;

        public bool EsAdministrador =>
            HaySesionActiva &&
            string.Equals(
                UsuarioActivo.Rol,
                "Administrador",
                StringComparison.OrdinalIgnoreCase);

        public bool EsCliente =>
            HaySesionActiva &&
            string.Equals(
                UsuarioActivo.Rol,
                "Cliente",
                StringComparison.OrdinalIgnoreCase);

        public void IniciarSesion(Usuario usuario)
        {
            UsuarioActivo = usuario;
        }

        public void CerrarSesion()
        {
            UsuarioActivo = null;
        }
    }
}

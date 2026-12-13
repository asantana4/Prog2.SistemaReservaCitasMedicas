using Prog2.SistemaReservaCitasMedicas.Core;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Prog2.SistemaReservaCitasMedicas.Data.Interfaces
{
    public interface IUsuarioRepository
    {
        Usuario Login(string correo, string contrasenaHash);
        void Insertar(Usuario usuario);
        void Actualizar(Usuario usuario);
        void CambiarEstado(int idUsuario, bool estado);
        List<Usuario> ListarTodos();
        List<Usuario> ListarClientesActivos();
    }
}

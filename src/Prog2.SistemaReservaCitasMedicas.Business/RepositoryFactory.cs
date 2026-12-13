using Prog2.SistemaReservaCitasMedicas.Data;
using Prog2.SistemaReservaCitasMedicas.Data.Interfaces;
using Prog2.SistemaReservaCitasMedicas.Data.Repositories;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Prog2.SistemaReservaCitasMedicas.Business
{
    public static class RepositoryFactory
    {
        public static IUsuarioRepository CrearUsuarioRepository()
        {
            return new UsuarioRepository();
        }

        public static IServicioRepository CrearServicioRepository()
        {
            return new ServicioRepository();
        }

        public static IReservaRepository CrearReservaRepository()
        {
            return new ReservaRepository();
        }
    }
}

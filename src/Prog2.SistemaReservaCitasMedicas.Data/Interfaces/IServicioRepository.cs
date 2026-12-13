using Prog2.SistemaReservaCitasMedicas.Core;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Prog2.SistemaReservaCitasMedicas.Data.Interfaces
{
    public interface IServicioRepository
    {
        void Insertar(Servicio servicio);
        void Actualizar(Servicio servicio);
        void CambiarEstado(int idServicio, bool estado);
        List<Servicio> ListarTodos();
        List<Servicio> ListarActivos();
    }
}

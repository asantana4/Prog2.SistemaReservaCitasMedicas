using Prog2.SistemaReservaCitasMedicas.Core;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Prog2.SistemaReservaCitasMedicas.Data.Interfaces
{
    public interface IReservaRepository
    {
        void Registrar(int idUsuario, int idServicio, DateTime fechaHora);
        void Modificar(
            int idReserva, DateTime? nuevaFechaHora, string nuevoEstado);
        List<Reserva> ObtenerReporte(
            int? idUsuario,
            DateTime? fechaInicio,
            DateTime? fechaFin,
            string estado);
    }
}

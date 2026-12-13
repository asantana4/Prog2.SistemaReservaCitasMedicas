using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Prog2.SistemaReservaCitasMedicas.Core
{
    public class Reserva
    {
        public int IdReserva { get; set; }
        public int IdUsuario { get; set; }
        public int IdServicio { get; set; }
        public DateTime FechaHora { get; set; }
        public string Estado { get; set; }

        // Propiedades informativas para DataGridView y Reportes
        public string NombrePaciente { get; set; }
        public string CorreoPaciente { get; set; }
        public string NombreServicio { get; set; }
        public int DuracionMinutos { get; set; }
        public decimal PrecioServicio { get; set; }

        public DateTime FechaHoraFin
        {
            get { return FechaHora.AddMinutes(DuracionMinutos); }
        }
    }
}

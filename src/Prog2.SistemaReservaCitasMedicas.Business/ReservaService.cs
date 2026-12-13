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
    public class ReservaService
    {
        private readonly IReservaRepository _reservaRepository;
        private readonly EmailService _emailService;

        public ReservaService()
        {
            _reservaRepository = RepositoryFactory.CrearReservaRepository();
            _emailService = new EmailService();
        }

        public void RegistrarReserva(
            int idUsuario,
            int idServicio,
            DateTime fechaHora,
            string correoPaciente = null,
            string nombrePaciente = null,
            string nombreServicio = null)
        {
            if (idUsuario <= 0)
                throw new ArgumentException("Seleccione un paciente válido.");

            if (idServicio <= 0)
                throw new ArgumentException("Seleccione un servicio médico.");

            if (fechaHora <= DateTime.Now)
            {
                throw new ArgumentException(
                    "La fecha y hora de la cita deben ser futuras.");
            }

            _reservaRepository.Registrar(idUsuario, idServicio, fechaHora);

            try
            {
                _emailService.EnviarConfirmacionCita(
                    correoPaciente, nombrePaciente, nombreServicio, fechaHora);
            }
            catch
            {
                // Si falla el servidor SMTP, la cita ya quedó guardada en SQL
            }
        }

        public void ReprogramarReserva(int idReserva, DateTime nuevaFechaHora)
        {
            if (idReserva <= 0)
                throw new ArgumentException("Seleccione una reserva válida.");

            if (nuevaFechaHora <= DateTime.Now)
            {
                throw new ArgumentException(
                    "La nueva fecha y hora deben ser futuras.");
            }

            _reservaRepository.Modificar(
                idReserva, nuevaFechaHora, "Reprogramada");
        }

        public void CancelarReserva(int idReserva)
        {
            if (idReserva <= 0)
                throw new ArgumentException("Seleccione una reserva válida.");

            _reservaRepository.Modificar(idReserva, null, "Cancelada");
        }

        public List<Reserva> ObtenerReporte(
            int? idUsuario,
            DateTime? fechaInicio,
            DateTime? fechaFin,
            string estado)
        {
            int? filtroUsuario = idUsuario;

            if (SesionActual.Instancia.HaySesionActiva &&
                !SesionActual.Instancia.EsAdministrador)
            {
                filtroUsuario =
                    SesionActual.Instancia.UsuarioActivo.IdUsuario;
            }

            return _reservaRepository.ObtenerReporte(
                filtroUsuario, fechaInicio, fechaFin, estado);
        }
    }
}

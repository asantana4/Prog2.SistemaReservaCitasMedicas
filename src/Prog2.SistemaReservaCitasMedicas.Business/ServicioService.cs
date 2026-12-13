using Prog2.SistemaReservaCitasMedicas.Core;
using Prog2.SistemaReservaCitasMedicas.Data.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Prog2.SistemaReservaCitasMedicas.Business
{
    public class ServicioService
    {
        private readonly IServicioRepository _servicioRepository;

        public ServicioService()
        {
            _servicioRepository = RepositoryFactory.CrearServicioRepository();
        }

        public void GuardarServicio(Servicio servicio)
        {
            if (servicio == null)
                throw new ArgumentNullException(nameof(servicio));

            if (string.IsNullOrWhiteSpace(servicio.Nombre))
            {
                throw new ArgumentException(
                    "El nombre del servicio es obligatorio.");
            }

            if (servicio.Precio <= 0)
            {
                throw new ArgumentException(
                    "El precio debe ser mayor que cero.");
            }

            if (servicio.Duracion < 5 || servicio.Duracion > 480)
            {
                throw new ArgumentException(
                    "La duración debe estar entre 5 y 480 minutos.");
            }

            servicio.Nombre = servicio.Nombre.Trim();
            servicio.Descripcion = servicio.Descripcion?.Trim();

            if (servicio.IdServicio == 0)
            {
                _servicioRepository.Insertar(servicio);
            }
            else
            {
                _servicioRepository.Actualizar(servicio);
            }
        }

        public void CambiarEstado(int idServicio, bool nuevoEstado)
        {
            _servicioRepository.CambiarEstado(idServicio, nuevoEstado);
        }

        public List<Servicio> ListarTodos()
        {
            return _servicioRepository.ListarTodos();
        }

        public List<Servicio> ListarActivos()
        {
            return _servicioRepository.ListarActivos();
        }
    }
}

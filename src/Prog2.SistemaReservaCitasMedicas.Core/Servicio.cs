using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Prog2.SistemaReservaCitasMedicas.Core
{
    public class Servicio
    {
        public int IdServicio { get; set; }
        public string Nombre { get; set; }
        public string Descripcion { get; set; }
        public decimal Precio { get; set; }
        public int Duracion { get; set; }
        public bool Estado { get; set; }

        public string DescripcionCombo
        {
            get { return $"{Nombre} ({Duracion} min - RD$ {Precio:N2})"; }
        }
    }
}

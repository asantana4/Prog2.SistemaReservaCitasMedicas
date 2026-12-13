using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Prog2.SistemaReservaCitasMedicas.Data
{
    internal class ConexionBD
    {
        private readonly string _cadenaConexion;

        public ConexionBD()
        {
            _cadenaConexion = ConfigurationManager
                .ConnectionStrings["DBCitasMedicas"].ConnectionString;
        }

        public SqlConnection ObtenerConexion()
        {
            return new SqlConnection(_cadenaConexion);
        }
    }
}

//using System;
//using System.Windows.Forms;
//using Prog2.SistemaReservaCitasMedicas.Core;

//namespace Prog2.SistemaReservaCitasMedicas.UI
//{
//    static class Program
//    {
//        [STAThread]
//        static void Main()
//        {
//            Application.EnableVisualStyles();
//            Application.SetCompatibleTextRenderingDefault(false);

//            // --- ATAJO DE DESARROLLO (quitar antes de entregar) ---
//            SesionActual.Instancia.IniciarSesion(new Usuario
//            {
//                IdUsuario = 1,
//                Nombre = "Alexander Santana",
//                Correo = "admin@clinicasantanaperez.com",
//                Rol = "Administrador",
//                Estado = true
//            });

//            // Abre el menú principal directamente sin pasar por FrmLogin:
//            Application.Run(new FrmPrincipal());

            // Si quieres probar un módulo aislado, comenta la línea de arriba
            // y descomenta el que estés diseñando:
            //Application.Run(new FrmServicios());
            //Application.Run(new FrmUsuarios());
            //Application.Run(new FrmReservas());
            //Application.Run(new FrmReportes());
//        }
//    }
//}



using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Prog2.SistemaReservaCitasMedicas.UI
{
    internal static class Program
    {
        /// <summary>
        /// The main entry point for the application.
        /// </summary>
        [STAThread]
        static void Main()
        {
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);
            Application.Run(new FrmLogin());
        }
    }
}

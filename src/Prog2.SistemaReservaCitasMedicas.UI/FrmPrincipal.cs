using System;
using System.Drawing;
using System.Windows.Forms;
using Guna.UI2.WinForms;
using System.Drawing.Drawing2D;
using Prog2.SistemaReservaCitasMedicas.Core;

namespace Prog2.SistemaReservaCitasMedicas.UI
{
    public partial class FrmPrincipal : Form
    {
        private Form _formularioActivo = null;

        public FrmPrincipal()
        {
            InitializeComponent();
            EstilosUI.AplicarEstilo(this);
            ConfigurarBotonCerrarSesion();
            ActualizarIconosMenu();
        }

        private void FrmPrincipal_Load(object sender, EventArgs e)
        {
            if (!SesionActual.Instancia.HaySesionActiva)
            {
                this.Close();
                return;
            }

            Usuario actual = SesionActual.Instancia.UsuarioActivo;
            MostrarPerfilUsuario(actual.Nombre, actual.Rol);

            bool esAdmin = SesionActual.Instancia.EsAdministrador;

            // Accesibles para Administrador y Cliente
            btnReservas.Visible = true;
            btnServicios.Visible = true;

            // Exclusivos del Administrador
            btnUsuarios.Visible = esAdmin;
            btnReportes.Visible = esAdmin;

            ActivarBotonMenu(btnReservas);
            AbrirFormularioEnPanel(new FrmReservas());
        }

        private static string ObtenerIniciales(string nombreCompleto)
        {
            string[] partes = nombreCompleto.Split(
                new[] { ' ' }, StringSplitOptions.RemoveEmptyEntries);

            if (partes.Length == 0)
            {
                return "U";
            }

            if (partes.Length == 1)
            {
                return partes[0].Substring(0, 1).ToUpper();
            }

            string primera = partes[0].Substring(0, 1);
            string segunda = partes[1].Substring(0, 1);
            return (primera + segunda).ToUpper();
        }

        private void MostrarPerfilUsuario(
            string nombreCompleto, string rol)
        {
            string nombreLimpio = string.IsNullOrWhiteSpace(nombreCompleto)
                ? "Usuario"
                : nombreCompleto.Trim();

            lblNombreUsuario.Text = nombreLimpio;
            btnInicialesAvatar.Text = ObtenerIniciales(nombreLimpio);
            btnRolBadge.Text = string.IsNullOrWhiteSpace(rol)
                ? "Usuario"
                : rol.Trim();

            btnInicialesAvatar.HoverState.FillColor =
                btnInicialesAvatar.FillColor;
            btnInicialesAvatar.PressedColor =
                btnInicialesAvatar.FillColor;

            btnRolBadge.HoverState.FillColor =
                btnRolBadge.FillColor;
            btnRolBadge.PressedColor =
                btnRolBadge.FillColor;

            btnInicialesAvatar.Text =
                ObtenerIniciales(nombreLimpio);
            btnInicialesAvatar.HoverState.FillColor =
                btnInicialesAvatar.FillColor;
            btnInicialesAvatar.PressedColor =
                btnInicialesAvatar.FillColor;
            btnInicialesAvatar.CheckedState.FillColor =
                btnInicialesAvatar.FillColor;

            btnRolBadge.AutoRoundedCorners = false;
            btnRolBadge.BorderThickness = 0;
            btnRolBadge.BackColor = pnlPerfilUsuario.FillColor;
            btnRolBadge.BorderRadius =
                Math.Max(6, (btnRolBadge.Height / 2) - 2);
        }

        private void ActivarBotonMenu(Guna2GradientButton botonSeleccionado)
        {
            Guna2GradientButton[] botonesMenu =
            {
                btnReservas,
                btnServicios,
                btnUsuarios,
                btnReportes
            };

            foreach (Guna2GradientButton btn in botonesMenu)
            {
                if (btn == botonSeleccionado)
                {
                    btn.FillColor = EstilosUI.AzulDegradadoInicio;
                    btn.FillColor2 = EstilosUI.AzulCobalto;
                    btn.ForeColor = Color.White;
                }
                else
                {
                    btn.FillColor = Color.White;
                    btn.FillColor2 = Color.White;
                    btn.ForeColor = EstilosUI.AzulCobalto;
                }
            }
            ActualizarIconosMenu();
        }

        private void ConfigurarBotonCerrarSesion()
        {
            btnCerrarSesion.AutoSize = false;
            btnCerrarSesion.Padding = new Padding(0);
            btnCerrarSesion.BorderRadius =
                btnCerrarSesion.Height / 2;

            Color rojoBase = Color.FromArgb(220, 53, 69);
            Color rojoOscuro = Color.FromArgb(195, 40, 55);
            Color rojoHover = Color.FromArgb(200, 42, 58);

            btnCerrarSesion.FillColor = rojoBase;
            btnCerrarSesion.HoverState.FillColor = rojoHover;
            btnCerrarSesion.PressedColor = rojoOscuro;

            if (btnCerrarSesion is Guna.UI2.WinForms.Guna2GradientButton
                gradBtn)
            {
                gradBtn.FillColor2 = rojoOscuro;
                gradBtn.HoverState.FillColor2 =
                    Color.FromArgb(170, 30, 45);
            }

            btnCerrarSesion.Image?.Dispose();
            btnCerrarSesion.Image =
                EstilosUI.CrearIconoMenu("salir", Color.White);
        }

        private void ActualizarIconosMenu()
        {
            AsignarIconoSegunEstado(btnReservas, "citas");
            AsignarIconoSegunEstado(btnServicios, "servicios");
            AsignarIconoSegunEstado(btnUsuarios, "usuarios");
            AsignarIconoSegunEstado(btnReportes, "reportes");
        }

        private void AsignarIconoSegunEstado(
            Guna2GradientButton boton, string tipo)
        {
            if (boton == null) return;

            bool esActivo = boton.ForeColor == Color.White ||
                boton.FillColor == EstilosUI.AzulCobalto;
            Color colorIcono = esActivo
                ? Color.White
                : EstilosUI.AzulCobalto;

            boton.Image?.Dispose();
            boton.Image = EstilosUI.CrearIconoMenu(tipo, colorIcono);
        }

        private void AbrirFormularioEnPanel(Form formularioHijo)
        {
            if (_formularioActivo != null)
            {
                _formularioActivo.Close();
            }

            _formularioActivo = formularioHijo;
            formularioHijo.TopLevel = false;
            formularioHijo.FormBorderStyle = FormBorderStyle.None;
            formularioHijo.Dock = DockStyle.Fill;

            panelContenedor.Controls.Clear();
            panelContenedor.Controls.Add(formularioHijo);
            panelContenedor.Tag = formularioHijo;
            formularioHijo.BringToFront();
            formularioHijo.Show();
        }

        private void btnReservas_Click(object sender, EventArgs e)
        {
            ActivarBotonMenu(btnReservas);
            AbrirFormularioEnPanel(new FrmReservas());
        }

        private void btnServicios_Click(object sender, EventArgs e)
        {
            ActivarBotonMenu(btnServicios);
            AbrirFormularioEnPanel(new FrmServicios());
        }

        private void btnUsuarios_Click(object sender, EventArgs e)
        {
            if (!SesionActual.Instancia.EsAdministrador) return;
            ActivarBotonMenu(btnUsuarios);
            AbrirFormularioEnPanel(new FrmUsuarios());
        }

        private void btnReportes_Click(object sender, EventArgs e)
        {
            if (!SesionActual.Instancia.EsAdministrador) return;
            ActivarBotonMenu(btnReportes);
            AbrirFormularioEnPanel(new FrmReportes());
        }

        private void btnCerrarSesión_Click(object sender, EventArgs e)
        {
            SesionActual.Instancia.CerrarSesion();
            this.Close();
        }
    }
}

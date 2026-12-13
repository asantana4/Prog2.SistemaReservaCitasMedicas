using Prog2.SistemaReservaCitasMedicas.Business;
using Prog2.SistemaReservaCitasMedicas.Core;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Prog2.SistemaReservaCitasMedicas.UI
{
    public partial class FrmLogin : Form
    {
        private readonly UsuarioService _usuarioService;
        private bool _esModoRegistro = false;

        public FrmLogin()
        {
            InitializeComponent();
            EstilosUI.AplicarEstilo(this);
            _usuarioService = new UsuarioService();
        }

        private void btnAccion_Click(object sender, EventArgs e)
        {
            try
            {
                string correo = txtCorreo.Text.Trim();
                string contrasena = txtContrasena.Text.Trim();

                if (string.IsNullOrWhiteSpace(correo) ||
                    string.IsNullOrWhiteSpace(contrasena))
                {
                    MessageBox.Show(
                        "Complete su correo y contraseña.",
                        "Campos requeridos",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Warning);
                    return;
                }

                if (_esModoRegistro)
                {
                    string nombre = txtNombre.Text.Trim();
                    if (string.IsNullOrWhiteSpace(nombre))
                    {
                        MessageBox.Show(
                            "Ingrese su nombre completo.",
                            "Campo requerido",
                            MessageBoxButtons.OK,
                            MessageBoxIcon.Warning);
                        return;
                    }

                    _usuarioService.RegistrarPaciente(
                        nombre, correo, contrasena);

                    MessageBox.Show(
                        "Cuenta creada exitosamente. Ya puede iniciar sesión.",
                        "Registro completado",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Information);

                    txtNombre.Clear();
                    txtContrasena.Clear();
                    lnkRegistro_LinkClicked(null, null);
                    return;
                }

                Usuario usuario = _usuarioService.IniciarSesion(
                    correo, contrasena);

                if (usuario == null)
                {
                    MessageBox.Show(
                        "Credenciales incorrectas o usuario inactivo.",
                        "Acceso denegado",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Error);
                    return;
                }

                SesionActual.Instancia.IniciarSesion(usuario);
                AbrirMenuPrincipal();
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    ex.Message,
                    "Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }

        private void lnkRegistro_LinkClicked(object sender, 
            LinkLabelLinkClickedEventArgs e)
        {
            _esModoRegistro = !_esModoRegistro;
            txtNombre.Visible = _esModoRegistro;
            txtContrasena.Clear();

            if (_esModoRegistro)
            {
                lblTitulo.Text = "Registro de Paciente";
                btnAccion.Text = "Crear Cuenta";
                lnkRegistro.Text = "¿Ya tienes cuenta? Inicia sesión";
                txtNombre.Focus();
            }
            else
            {
                lblTitulo.Text = "Iniciar Sesión";
                btnAccion.Text = "Ingresar";
                lnkRegistro.Text = "¿No tienes cuenta? Regístrate";
                txtCorreo.Focus();
            }
        }

        private void AbrirMenuPrincipal()
        {
            var frmPrincipal = new FrmPrincipal();
            frmPrincipal.FormClosed += (s, args) =>
            {
                if (!SesionActual.Instancia.HaySesionActiva)
                {
                    txtContrasena.Clear();
                    this.Show();
                }
                else
                {
                    Application.Exit();
                }
            };

            this.Hide();
            frmPrincipal.Show();
        }

        private void btnSalir_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }
    }
}

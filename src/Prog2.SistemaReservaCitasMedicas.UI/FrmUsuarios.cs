using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;
using Guna.UI2.WinForms;
using Prog2.SistemaReservaCitasMedicas.Business;
using Prog2.SistemaReservaCitasMedicas.Core;

namespace Prog2.SistemaReservaCitasMedicas.UI
{
    public partial class FrmUsuarios : Form
    {
        private readonly UsuarioService _usuarioService;
        private List<Usuario> _listaUsuarios = new List<Usuario>();
        private Usuario _usuarioSeleccionado;

        public FrmUsuarios()
        {
            InitializeComponent();
            EstilosUI.AplicarEstilo(this);
            _usuarioService = new UsuarioService();
            EstilosUI.ConfigurarEncabezadoModulo(
                picIconoModulo, lblTitulo, lblSubtitulo, "usuarios");

            ConfigurarControlesVisuales();
        }

        private void ConfigurarControlesVisuales()
        {
            Color fondoForm = Color.FromArgb(235, 247, 254);
            btnCerrar.BackColor = fondoForm;
            btnCerrar.FillColor = fondoForm;
            btnCerrar.IconColor = EstilosUI.AzulCobalto;
            btnCerrar.HoverState.FillColor = Color.FromArgb(220, 53, 69);
            btnCerrar.HoverState.IconColor = Color.White;

            new Guna2DragControl
            {
                TargetControl = this,
                TransparentWhileDrag = false
            };
            new Guna2DragControl
            {
                TargetControl = lblTitulo,
                TransparentWhileDrag = false
            };
            new Guna2DragControl
            {
                TargetControl = lblSubtitulo,
                TransparentWhileDrag = false
            };

            btnAvatarDetalle.FillColor = EstilosUI.AzulCielo;
            btnAvatarDetalle.HoverState.FillColor = EstilosUI.AzulCielo;
            btnAvatarDetalle.PressedColor = EstilosUI.AzulCielo;

            tglEstado.CheckedState.FillColor = EstilosUI.AzulCobalto;
            cmbRol.Items.Clear();
            cmbRol.Items.AddRange(new object[] { "Cliente", "Administrador" });
            cmbRol.SelectedIndex = 0;
        }

        private void FrmUsuarios_Load(object sender, EventArgs e)
        {
            if (!SesionActual.Instancia.HaySesionActiva || 
                !SesionActual.Instancia.EsAdministrador)
            {
                MessageBox.Show(
                    "Acceso restringido: módulo exclusivo para administradores.",
                    "Acceso denegado",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);
                this.Close();
                return;
            }
            CargarUsuarios();
            EstablecerModoCreacion();
        }

        private void CargarUsuarios()
        {
            try
            {
                _listaUsuarios = _usuarioService.ListarTodos();
                RenderizarDirectorio(_listaUsuarios);
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Error al cargar usuarios",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void RenderizarDirectorio(List<Usuario> usuarios)
        {
            flpUsuarios.SuspendLayout();
            flpUsuarios.Controls.Clear();

            if (usuarios.Count == 0)
            {
                Label lblVacio = new Label
                {
                    Width = 296,
                    Height = 80,
                    TextAlign = ContentAlignment.MiddleCenter,
                    Font = new Font("Segoe UI", 9.5f),
                    ForeColor = Color.FromArgb(130, 140, 150),
                    Text = "No se encontraron usuarios\ncon ese criterio de " +
                    "búsqueda."
                };
                flpUsuarios.Controls.Add(lblVacio);
                flpUsuarios.ResumeLayout();
                return;
            }

            foreach (Usuario usuario in usuarios)
            {
                bool seleccionado = _usuarioSeleccionado != null &&
                    _usuarioSeleccionado.IdUsuario == usuario.IdUsuario;
                flpUsuarios.Controls.Add(
                    CrearTarjetaContacto(usuario, seleccionado));
            }

            flpUsuarios.ResumeLayout();
        }

        private Guna2Panel CrearTarjetaContacto(
    Usuario usuario, bool seleccionado)
        {
            Color fondoTarjeta = seleccionado
                ? Color.FromArgb(235, 247, 254)
                : Color.White;

            Guna2Panel item = new Guna2Panel
            {
                Width = 296,
                Height = 68,
                BorderRadius = 14,
                FillColor = fondoTarjeta,
                Margin = new Padding(2, 3, 2, 3),
                Cursor = Cursors.Hand,
                Tag = usuario
            };

            Guna2CircleButton avatar = new Guna2CircleButton
            {
                Size = new Size(50, 50),
                Location = new Point(10, 0),
                BackColor = fondoTarjeta,
                Padding = new Padding(0),
                Font = new Font("Segoe UI", 8f, FontStyle.Bold),
                Text = ObtenerIniciales(usuario.Nombre),
                Cursor = Cursors.Hand
            };
            avatar.HoverState.FillColor = avatar.FillColor;

            Label lblNombreItem = new Label
            {
                Location = new Point(62, 13),
                Size = new Size(126, 20),
                Font = new Font("Segoe UI", 9.5f, FontStyle.Bold),
                ForeColor = Color.FromArgb(35, 45, 60),
                BackColor = Color.Transparent,
                Text = usuario.Nombre,
                AutoEllipsis = true,
                Cursor = Cursors.Hand
            };

            Label lblCorreoItem = new Label
            {
                Location = new Point(62, 35),
                Size = new Size(126, 18),
                Font = new Font("Segoe UI", 8f),
                ForeColor = Color.FromArgb(120, 128, 138),
                BackColor = Color.Transparent,
                Text = usuario.Correo,
                AutoEllipsis = true,
                Cursor = Cursors.Hand
            };

            Guna2Button badgeRol = new Guna2Button
            {
                Location = new Point(192, 21),
                Size = new Size(94, 26),
                BorderRadius = 13,
                BackColor = fondoTarjeta,
                Font = new Font("Segoe UI", 7.5f, FontStyle.Bold),
                Text = usuario.Rol,
                FillColor = seleccionado
                    ? EstilosUI.AzulCobalto
                    : Color.FromArgb(240, 242, 245),
                ForeColor = seleccionado
                    ? Color.White
                    : Color.FromArgb(80, 90, 105),
                Cursor = Cursors.Hand
            };
            badgeRol.HoverState.FillColor = badgeRol.FillColor;

            EventHandler alSeleccionar = (s, e) => SeleccionarUsuario(usuario);
            item.Click += alSeleccionar;
            avatar.Click += alSeleccionar;
            lblNombreItem.Click += alSeleccionar;
            lblCorreoItem.Click += alSeleccionar;
            badgeRol.Click += alSeleccionar;

            item.Controls.Add(avatar);
            item.Controls.Add(lblNombreItem);
            item.Controls.Add(lblCorreoItem);
            item.Controls.Add(badgeRol);

            return item;
        }

        private string ObtenerIniciales(string nombreCompleto)
        {
            if (string.IsNullOrWhiteSpace(nombreCompleto)) return "NU";

            string[] partes = nombreCompleto.Trim()
                .Split(new[] { ' ' }, StringSplitOptions.RemoveEmptyEntries);

            if (partes.Length == 1)
            {
                return partes[0]
                    .Substring(0, Math.Min(2, partes[0].Length))
                    .ToUpper();
            }

            return (partes[0][0].ToString() + partes[1][0].ToString())
                .ToUpper();
        }

        private void SeleccionarUsuario(Usuario usuario)
        {
            _usuarioSeleccionado = usuario;

            btnAvatarDetalle.Text = ObtenerIniciales(usuario.Nombre);
            lblNombreDetalle.Text = usuario.Nombre;
            lblSubDetalle.Text = $"ID #{usuario.IdUsuario} • {usuario.Rol}";
            lblContrasena.Text = "Nueva contraseña";
            txtContrasena.PlaceholderText = "••••••••";
            lblAyudaContrasena.Text = "Dejar vacío para conservar la actual";
            btnGuardar.Text = "Guardar Cambios";

            txtNombre.Text = usuario.Nombre;
            txtCorreo.Text = usuario.Correo;
            txtContrasena.Clear();
            cmbRol.SelectedItem = usuario.Rol;
            tglEstado.Checked = usuario.Estado;

            FiltrarYRenderizar();
        }

        private void EstablecerModoCreacion()
        {
            _usuarioSeleccionado = null;

            btnAvatarDetalle.Text = "+";
            lblNombreDetalle.Text = "Nuevo Usuario";
            lblSubDetalle.Text = "Completa los datos para registrar una cuenta";
            lblContrasena.Text = "Contraseña";
            txtContrasena.PlaceholderText = "Mínimo 6 caracteres";
            lblAyudaContrasena.Text = "Requerida para cuentas nuevas";
            btnGuardar.Text = "Registrar Usuario";

            txtNombre.Clear();
            txtCorreo.Clear();
            txtContrasena.Clear();
            cmbRol.SelectedIndex = 0;
            tglEstado.Checked = true;

            FiltrarYRenderizar();
            txtNombre.Focus();
        }

        private void FiltrarYRenderizar()
        {
            string filtro = txtBuscar.Text.Trim().ToLower();

            if (string.IsNullOrEmpty(filtro))
            {
                RenderizarDirectorio(_listaUsuarios);
                return;
            }

            List<Usuario> filtrados = _listaUsuarios
                .Where(u =>
                    (u.Nombre ?? string.Empty).ToLower().Contains(filtro) ||
                    (u.Correo ?? string.Empty).ToLower().Contains(filtro) ||
                    (u.Rol ?? string.Empty).ToLower().Contains(filtro))
                .ToList();

            RenderizarDirectorio(filtrados);
        }

        private void btnNuevo_Click(object sender, EventArgs e)
        {
            EstablecerModoCreacion();
        }

        private void txtBuscar_TextChanged(object sender, EventArgs e)
        {
            FiltrarYRenderizar();
        }

        private void txtNombre_TextChanged(object sender, EventArgs e)
        {
            if (_usuarioSeleccionado == null)
            {
                string texto = txtNombre.Text.Trim();
                btnAvatarDetalle.Text = string.IsNullOrEmpty(texto)
                    ? "+"
                    : ObtenerIniciales(texto);
            }
        }

        private void tglEstado_CheckedChanged(object sender, EventArgs e)
        {
            int idSesionActual = SesionActual.Instancia.UsuarioActivo?.IdUsuario
                ?? 0;

            if (_usuarioSeleccionado != null &&
                _usuarioSeleccionado.IdUsuario == idSesionActual &&
                !tglEstado.Checked)
            {
                MessageBox.Show(
                    "No puedes desactivar tu propia cuenta mientras tienes la " +
                    "sesión iniciada.",
                    "Acción bloqueada",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);
                tglEstado.Checked = true;
                return;
            }

            lblEstadoSwitch.Text = tglEstado.Checked
                ? "Cuenta activa"
                : "Cuenta inactiva";
        }

        private void btnGuardar_Click(object sender, EventArgs e)
        {
            try
            {
                bool esNuevo = _usuarioSeleccionado == null;
                string contrasenaPlana = txtContrasena.Text.Trim();

                if (esNuevo && string.IsNullOrWhiteSpace(contrasenaPlana))
                {
                    MessageBox.Show(
                        "Debe asignar una contraseña al usuario nuevo.",
                        "Validación",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Warning);
                    txtContrasena.Focus();
                    return;
                }

                Usuario usuario = new Usuario
                {
                    IdUsuario = esNuevo ? 0 : _usuarioSeleccionado.IdUsuario,
                    Nombre = txtNombre.Text.Trim(),
                    Correo = txtCorreo.Text.Trim(),
                    Contrasena = esNuevo ? string.Empty : _usuarioSeleccionado.
                    Contrasena,
                    Rol = cmbRol.SelectedItem?.ToString() ?? "Cliente",
                    Estado = tglEstado.Checked
                };

                _usuarioService.GuardarUsuario(usuario, contrasenaPlana);

                MessageBox.Show(
                    esNuevo
                        ? "Usuario registrado correctamente."
                        : "Cambios guardados correctamente.",
                    "Éxito",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);

                CargarUsuarios();
                EstablecerModoCreacion();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Validación",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void btnLimpiar_Click(object sender, EventArgs e)
        {
            if (_usuarioSeleccionado != null)
                SeleccionarUsuario(_usuarioSeleccionado);
            else
                EstablecerModoCreacion();
        }
    }
}
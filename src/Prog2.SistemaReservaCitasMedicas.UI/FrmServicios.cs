using Prog2.SistemaReservaCitasMedicas.Business;
using Prog2.SistemaReservaCitasMedicas.Core;
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;

namespace Prog2.SistemaReservaCitasMedicas.UI
{
    public partial class FrmServicios : Form
    {
        private readonly ServicioService _servicioService;
        private List<Servicio> _listaServicios = new List<Servicio>();
        private int _idServicioSeleccionado = 0;

        public FrmServicios()
        {
            InitializeComponent();
            EstilosUI.AplicarEstilo(this);
            EstilosUI.ConfigurarEncabezadoModulo(
                picIconoModulo, lblTitulo, lblSubtitulo, "servicios");

            btnCerrar.BackColor = Color.FromArgb(235, 247, 254);
            btnCerrar.FillColor = Color.FromArgb(235, 247, 254);
            btnCerrar.IconColor = EstilosUI.AzulCobalto; // Equivale a RGB(38, 88, 166)
            btnCerrar.HoverState.FillColor = Color.FromArgb(220, 53, 69);
            btnCerrar.HoverState.IconColor = Color.White;

            _servicioService = new ServicioService();
            tglEstado.CheckedState.FillColor = EstilosUI.AzulCobalto;

            // Garantiza que la X blanca se dibuje en el centro del botón
            btnCerrar.Text = "X";

            // Permite mover la ventana sin volverla transparente
            new Guna.UI2.WinForms.Guna2DragControl
            {
                TargetControl = this,
                TransparentWhileDrag = false
            };
            new Guna.UI2.WinForms.Guna2DragControl
            {
                TargetControl = lblTitulo,
                TransparentWhileDrag = false
            };

            btnCerrar.HoverState.FillColor = Color.FromArgb(220, 53, 69);
            btnCerrar.HoverState.IconColor = Color.White;
        }

        private void FrmServicios_Load(object sender, EventArgs e)
        {
            if (!SesionActual.Instancia.HaySesionActiva) return;

            bool esAdmin = SesionActual.Instancia.EsAdministrador;

            // 1. Ocultar el panel izquierdo de crear/editar si es Cliente
            pnlFormulario.Visible = esAdmin;

            if (!esAdmin)
            {
                // 2. Expandir el panel derecho del listado para ocupar todo el ancho
                int margenIzquierdo = pnlFormulario.Left;
                int anchoDisponible = pnlTabla.Right - margenIzquierdo;

                pnlTabla.Left = margenIzquierdo;
                pnlTabla.Width = anchoDisponible;
                pnlTabla.Anchor = AnchorStyles.Top | AnchorStyles.Bottom |
                                  AnchorStyles.Left | AnchorStyles.Right;

                lblSubtitulo.Text =
                    "Consulta los servicios médicos disponibles y sus tarifas";
            }

            CargarServicios();
        }

        private void CargarServicios()
        {
            try
            {
                bool esAdmin = SesionActual.Instancia.EsAdministrador;

                _listaServicios = esAdmin
                    ? _servicioService.ListarTodos()
                    : _servicioService.ListarActivos();

                dgvServicios.DataSource = null;
                dgvServicios.DataSource = _listaServicios;

                ConfigurarColumnas();
                AplicarPermisosColumnas();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Error al cargar servicios",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void ConfigurarColumnas()
        {
            if (dgvServicios.Columns["IdServicio"] != null)
            {
                dgvServicios.Columns["IdServicio"].HeaderText = "ID";
                dgvServicios.Columns["IdServicio"].AutoSizeMode =
                    DataGridViewAutoSizeColumnMode.AllCells;
            }

            if (dgvServicios.Columns["Precio"] != null)
            {
                dgvServicios.Columns["Precio"].AutoSizeMode =
                    DataGridViewAutoSizeColumnMode.AllCells;
                dgvServicios.Columns["Precio"].DefaultCellStyle.Format = "N2";
            }

            if (dgvServicios.Columns["Duracion"] != null)
            {
                dgvServicios.Columns["Duracion"].HeaderText = "Duración";
                dgvServicios.Columns["Duracion"].AutoSizeMode =
                    DataGridViewAutoSizeColumnMode.AllCells;
            }

            if (dgvServicios.Columns["Estado"] != null)
            {
                dgvServicios.Columns["Estado"].AutoSizeMode =
                    DataGridViewAutoSizeColumnMode.AllCells;
            }

            // Ocultar la propiedad auxiliar usada en los ComboBox
            if (dgvServicios.Columns["DescripcionCombo"] != null)
            {
                dgvServicios.Columns["DescripcionCombo"].Visible = false;
            }

            // Agregar la columna "Acción" con el enlace "Editar" si no existe
            if (dgvServicios.Columns["colEditar"] == null)
            {
                var colEditar = new DataGridViewLinkColumn
                {
                    Name = "colEditar",
                    HeaderText = "Acción",
                    Text = "Editar",
                    UseColumnTextForLinkValue = true,
                    AutoSizeMode = DataGridViewAutoSizeColumnMode.AllCells,
                    LinkColor = Color.FromArgb(29, 78, 216),
                    ActiveLinkColor = Color.Navy,
                    VisitedLinkColor = Color.FromArgb(29, 78, 216),
                    TrackVisitedState = false,
                    LinkBehavior = LinkBehavior.HoverUnderline
                };

                dgvServicios.Columns.Add(colEditar);
            }

            // Mantenerla siempre al extremo derecho incluso al recargar datos
            dgvServicios.Columns["colEditar"].DisplayIndex =
                dgvServicios.Columns.Count - 1;
        }

        private void AplicarPermisosColumnas()
        {
            if (SesionActual.Instancia.EsAdministrador) return;

            if (dgvServicios.Columns["Estado"] != null)
                dgvServicios.Columns["Estado"].Visible = false;

            if (dgvServicios.Columns["colEditar"] != null)
                dgvServicios.Columns["colEditar"].Visible = false;

            if (dgvServicios.Columns["colCambiarEstado"] != null)
                dgvServicios.Columns["colCambiarEstado"].Visible = false;
        }

        private void MostrarEnTabla(List<Servicio> datos)
        {
            dgvServicios.DataSource = null;
            dgvServicios.DataSource = datos;
            dgvServicios.Cursor = Cursors.Hand;

            if (dgvServicios.Columns["Descripción"] != null)
                dgvServicios.Columns["Descripción"].Visible = false;

            if (dgvServicios.Columns["IdServicio"] != null)
                dgvServicios.Columns["IdServicio"].HeaderText = "ID";
            if (dgvServicios.Columns["Precio"] != null)
                dgvServicios.Columns["Precio"].DefaultCellStyle.Format = "N2";
            if (dgvServicios.Columns["Duracion"] != null)
                dgvServicios.Columns["Duracion"].HeaderText = "Duración (min)";

            if (dgvServicios.Columns["ColEditar"] == null)
            {
                DataGridViewLinkColumn colEditar = new DataGridViewLinkColumn
                {
                    Name = "ColEditar",
                    HeaderText = "Acción",
                    Text = "Editar",
                    UseColumnTextForLinkValue = true,
                    LinkColor = EstilosUI.AzulCobalto,
                    ActiveLinkColor = EstilosUI.AzulCielo,
                    Width = 70
                };
                dgvServicios.Columns.Add(colEditar);
            }

            dgvServicios.Columns["ColEditar"].DisplayIndex =
                dgvServicios.Columns.Count - 1;
        }

        private void EstablecerModoCreacion()
        {
            _idServicioSeleccionado = 0;
            lblTituloForm.Text = "Nuevo Servicio";
            btnGuardar.Text = "Registrar Servicio";
            btnLimpiar.Text = "Limpiar campos";

            txtNombre.Clear();
            txtDescripcion.Clear();
            txtPrecio.Clear();
            txtDuracion.Clear();
            tglEstado.Checked = true;
            dgvServicios.ClearSelection();
            txtNombre.Focus();
        }

        private void EstablecerModoEdicion(Servicio servicio)
        {
            _idServicioSeleccionado = servicio.IdServicio;
            lblTituloForm.Text = $"Editando Servicio #{servicio.IdServicio}";
            btnGuardar.Text = "Guardar Cambios";
            btnLimpiar.Text = "Cancelar edición";

            txtNombre.Text = servicio.Nombre;
            txtDescripcion.Text = servicio.Descripcion;
            txtPrecio.Text = servicio.Precio.ToString("0.##");
            txtDuracion.Text = servicio.Duracion.ToString();
            tglEstado.Checked = servicio.Estado;
        }

        private Servicio ConstruirServicioDesdeFormulario()
        {
            if (!decimal.TryParse(txtPrecio.Text.Trim(), out decimal precio))
                throw new Exception("Ingrese un precio numérico válido.");

            if (!int.TryParse(txtDuracion.Text.Trim(), out int duracion))
                throw new Exception(
                    "Ingrese la duración en minutos (número entero).");

            return new Servicio
            {
                IdServicio = _idServicioSeleccionado,
                Nombre = txtNombre.Text.Trim(),
                Descripcion = txtDescripcion.Text.Trim(),
                Precio = precio,
                Duracion = duracion,
                Estado = tglEstado.Checked
            };
        }

        private void btnGuardar_Click(object sender, EventArgs e)
        {
            if (!SesionActual.Instancia.EsAdministrador) return;
            try
            {
                bool esNuevo = _idServicioSeleccionado == 0;
                Servicio servicio = ConstruirServicioDesdeFormulario();
                _servicioService.GuardarServicio(servicio);

                MessageBox.Show(
                    esNuevo
                        ? "Servicio registrado correctamente."
                        : "Cambios guardados correctamente.",
                    "Éxito", MessageBoxButtons.OK, MessageBoxIcon.Information);

                CargarServicios();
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
            EstablecerModoCreacion();
        }

        private void tglEstado_CheckedChanged(object sender, EventArgs e)
        {
            lblEstadoSwitch.Text = tglEstado.Checked
                ? "Servicio disponible"
                : "Servicio inactivo";
        }

        private void txtBuscar_TextChanged(object sender, EventArgs e)
        {
            string filtro = txtBuscar.Text.Trim().ToLower();

            if (string.IsNullOrEmpty(filtro))
            {
                MostrarEnTabla(_listaServicios);
                return;
            }

            List<Servicio> filtrados = _listaServicios
                .Where(s =>
                    (s.Nombre ?? string.Empty).ToLower().Contains(filtro) ||
                    (s.Descripcion ?? string.Empty).ToLower().Contains(filtro))
                .ToList();

            MostrarEnTabla(filtrados);
        }

        private void dgvServicios_CellClick(
            object sender, DataGridViewCellEventArgs e)
        {
            if (!SesionActual.Instancia.EsAdministrador) return;
            if (e.RowIndex < 0) return;

            if (dgvServicios.Rows[e.RowIndex].DataBoundItem is Servicio seleccionado)
            {
                EstablecerModoEdicion(seleccionado);
            }
        }

        private void btnCerrar_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
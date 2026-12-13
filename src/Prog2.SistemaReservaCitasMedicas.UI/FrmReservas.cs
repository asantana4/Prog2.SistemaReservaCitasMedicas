using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;
using Guna.UI2.WinForms;
using Prog2.SistemaReservaCitasMedicas.Business;
using Prog2.SistemaReservaCitasMedicas.Core;
using System.Threading.Tasks;
using Prog2.SistemaReservaCitasMedicas.Business.Helpers;

namespace Prog2.SistemaReservaCitasMedicas.UI
{
    public partial class FrmReservas : Form
    {
        private readonly ReservaService _reservaService;
        private readonly ServicioService _servicioService;
        private readonly UsuarioService _usuarioService;
        private Dictionary<int, string> _nombresServicios;
        private readonly EmailService _emailService = new EmailService();

        private List<Reserva> _listaReservas = new List<Reserva>();
        private List<Usuario> _listaUsuarios = new List<Usuario>();
        private List<Servicio> _listaServicios = new List<Servicio>();

        private Reserva _reservaEnEdicion;
        private TimeSpan? _horaSeleccionada;
        private string _estadoFiltro = "Todas";

        private readonly TimeSpan[] _bloquesHorario = new[]
        {
            new TimeSpan(8, 30, 0),
            new TimeSpan(9, 0, 0),
            new TimeSpan(9, 30, 0),
            new TimeSpan(10, 0, 0),
            new TimeSpan(10, 30, 0),
            new TimeSpan(11, 0, 0),
            new TimeSpan(14, 0, 0),
            new TimeSpan(14, 30, 0),
            new TimeSpan(15, 0, 0)
        };

        public FrmReservas()
        {
            InitializeComponent();
            EstilosUI.AplicarEstilo(this);
            EstilosUI.ConfigurarEncabezadoModulo(
                picIconoModulo, lblTitulo, lblSubtitulo, "citas");

            _reservaService = new ReservaService();
            _servicioService = new ServicioService();
            _usuarioService = new UsuarioService();

            ConfigurarControlesVisuales();
            ConfigurarTabla();
        }

        private void ConfigurarControlesVisuales()
        {
            Color fondoForm = Color.FromArgb(235, 247, 254);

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

            dtpFecha.MinDate = DateTime.Today;
            dtpFecha.Value = DateTime.Today;

            btnEstadoDisp.HoverState.FillColor = btnEstadoDisp.FillColor;
            btnEstadoDisp.PressedColor = btnEstadoDisp.FillColor;

            ActualizarEstiloFiltros();
        }

        private void ConfigurarTabla()
        {
            dgvReservas.ColumnHeadersVisible = true;
            dgvReservas.ColumnHeadersHeightSizeMode =
                DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            dgvReservas.ColumnHeadersHeight = 36;
            dgvReservas.Columns.Clear();
            dgvReservas.AutoGenerateColumns = false;
            dgvReservas.SelectionMode =
                DataGridViewSelectionMode.FullRowSelect;
            dgvReservas.RowTemplate.Height = 38;

            dgvReservas.Columns.Add(new DataGridViewTextBoxColumn
            {
                Name = "IdReserva",
                HeaderText = "ID",
                DataPropertyName = "IdReserva",
                Width = 48
            });
            dgvReservas.Columns.Add(new DataGridViewTextBoxColumn
            {
                Name = "Paciente",
                HeaderText = "Paciente",
                DataPropertyName = "PacienteTexto",
                Width = 135
            });
            dgvReservas.Columns.Add(new DataGridViewTextBoxColumn
            {
                Name = "Servicio",
                HeaderText = "Servicio",
                DataPropertyName = "NombreServicio",
                Width = 145
            });
            dgvReservas.Columns.Add(new DataGridViewTextBoxColumn
            {
                Name = "FechaHora",
                HeaderText = "Fecha y Hora",
                DataPropertyName = "FechaHoraTexto",
                Width = 120
            });
            dgvReservas.Columns.Add(new DataGridViewTextBoxColumn
            {
                Name = "Estado",
                HeaderText = "Estado",
                DataPropertyName = "Estado",
                Width = 92
            });

            var colReprogramar = new DataGridViewButtonColumn
            {
                Name = "ColReprogramar",
                HeaderText = "Acciones",
                Text = "Reprogramar",
                UseColumnTextForButtonValue = true,
                FlatStyle = FlatStyle.Flat,
                Width = 86
            };
            colReprogramar.DefaultCellStyle.ForeColor =
                EstilosUI.AzulCobalto;

            var colCancelar = new DataGridViewButtonColumn
            {
                Name = "ColCancelar",
                HeaderText = "",
                Text = "Cancelar",
                UseColumnTextForButtonValue = true,
                FlatStyle = FlatStyle.Flat,
                Width = 72
            };
            colCancelar.DefaultCellStyle.ForeColor =
                Color.FromArgb(220, 53, 69);

            dgvReservas.Columns.Add(colReprogramar);
            dgvReservas.Columns.Add(colCancelar);
        }

        private void FrmReservas_Load(object sender, EventArgs e)
        {
            CargarCombos();
            CargarReservas();
            EstablecerModoCreacion();
        }

        private void CargarCombos()
        {
            try
            {
                Usuario activo = SesionActual.Instancia.UsuarioActivo;
                bool esAdmin = SesionActual.Instancia.EsAdministrador;

                _listaUsuarios = _usuarioService.ListarTodos();

                if (esAdmin)
                {
                    List<Usuario> usuariosActivos = _listaUsuarios
                        .Where(u => u.Estado)
                        .ToList();

                    cmbPaciente.DisplayMember = "Nombre";
                    cmbPaciente.ValueMember = "IdUsuario";
                    cmbPaciente.DataSource = usuariosActivos;
                    cmbPaciente.Enabled = true;
                }
                else if (activo != null)
                {
                    cmbPaciente.DisplayMember = "Nombre";
                    cmbPaciente.ValueMember = "IdUsuario";
                    cmbPaciente.DataSource = new List<Usuario> { activo };
                    cmbPaciente.SelectedValue = activo.IdUsuario;
                    cmbPaciente.Enabled = false;
                }

                _listaServicios = _servicioService.ListarActivos();

                var itemsServicio = _listaServicios
                    .Select(s => new
                    {
                        s.IdServicio,
                        Descripcion =
                            $"{s.Nombre} • RD$ {s.Precio:N0} • {s.Duracion}m"
                    })
                    .ToList();

                cmbServicio.DisplayMember = "Descripcion";
                cmbServicio.ValueMember = "IdServicio";
                cmbServicio.DataSource = itemsServicio;
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Error al cargar catálogos",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void CargarReservas()
        {
            try
            {
                _listaReservas = _reservaService
                    .ObtenerReporte(null, null, null, null);

                FiltrarTabla();
                RenderizarHorariosDisponibles();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Error al cargar reservas",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private string ObtenerNombrePaciente(int idUsuario)
        {
            Usuario usuario = _listaUsuarios
                .FirstOrDefault(u => u.IdUsuario == idUsuario);

            return usuario != null
                ? usuario.Nombre
                : $"Usuario #{idUsuario}";
        }

        private void RenderizarHorariosDisponibles()
        {
            flpHorarios.SuspendLayout();
            flpHorarios.Controls.Clear();

            DateTime fechaElegida = dtpFecha.Value.Date;

            HashSet<TimeSpan> horasOcupadas = _listaReservas
                .Where(r =>
                    r.FechaHora.Date == fechaElegida &&
                    !r.Estado.Equals(
                        "Cancelada", StringComparison.OrdinalIgnoreCase) &&
                    (_reservaEnEdicion == null ||
                     r.IdReserva != _reservaEnEdicion.IdReserva))
                .Select(r => r.FechaHora.TimeOfDay)
                .ToHashSet();

            foreach (TimeSpan bloque in _bloquesHorario)
            {
                bool ocupado = horasOcupadas.Contains(bloque);
                bool seleccionado = _horaSeleccionada.HasValue &&
                    _horaSeleccionada.Value == bloque;

                DateTime referencia = DateTime.Today.Add(bloque);
                string etiqueta = referencia.ToString("hh:mm tt");

                Guna2Button btnHora = new Guna2Button
                {
                    Size = new Size(102, 36),
                    BorderRadius = 10,
                    Margin = new Padding(3),
                    Font = new Font("Segoe UI", 8.5f, FontStyle.Bold),
                    Text = seleccionado ? $"✓ {etiqueta}" : etiqueta,
                    Enabled = !ocupado,
                    Cursor = ocupado ? Cursors.No : Cursors.Hand
                };

                if (ocupado)
                {
                    btnHora.FillColor = Color.FromArgb(240, 242, 245);
                    btnHora.ForeColor = Color.FromArgb(165, 172, 180);
                }
                else if (seleccionado)
                {
                    btnHora.FillColor = EstilosUI.AzulCobalto;
                    btnHora.ForeColor = Color.White;
                }
                else
                {
                    btnHora.FillColor = Color.White;
                    btnHora.ForeColor = Color.FromArgb(45, 55, 70);
                    btnHora.BorderThickness = 1;
                    btnHora.BorderColor = Color.FromArgb(215, 222, 230);
                }

                TimeSpan bloqueCopia = bloque;
                btnHora.Click += (s, e) => SeleccionarHorario(bloqueCopia);
                flpHorarios.Controls.Add(btnHora);
            }

            flpHorarios.ResumeLayout();
            ActualizarInsigniaDisponibilidad();
        }

        private void SeleccionarHorario(TimeSpan hora)
        {
            _horaSeleccionada = hora;
            RenderizarHorariosDisponibles();
        }

        private void ActualizarInsigniaDisponibilidad()
        {
            if (_horaSeleccionada.HasValue)
            {
                btnEstadoDisp.FillColor = Color.FromArgb(225, 247, 232);
                btnEstadoDisp.ForeColor = Color.FromArgb(25, 135, 84);
                btnEstadoDisp.Text = "● Horario disponible";
            }
            else
            {
                btnEstadoDisp.FillColor = Color.FromArgb(255, 244, 222);
                btnEstadoDisp.ForeColor = Color.FromArgb(180, 115, 15);
                btnEstadoDisp.Text = "● Selecciona un bloque horario";
            }

            btnEstadoDisp.HoverState.FillColor = btnEstadoDisp.FillColor;
            btnEstadoDisp.PressedColor = btnEstadoDisp.FillColor;
        }

        private string ObtenerNombreServicio(int idServicio)
        {
            if (_nombresServicios == null)
            {
                _nombresServicios = new ServicioService()
                    .ListarActivos()
                    .ToDictionary(s => s.IdServicio, s => s.Nombre);
            }

            return _nombresServicios.TryGetValue(
                idServicio, out string nombre)
                ? nombre
                : $"Servicio #{idServicio}";
        }

        private void FiltrarTabla()
        {
            IEnumerable<Reserva> consulta = _listaReservas;

            // Si es Cliente, solo puede consultar su propio historial
            if (!SesionActual.Instancia.EsAdministrador &&
                SesionActual.Instancia.UsuarioActivo != null)
            {
                int idActual =
                    SesionActual.Instancia.UsuarioActivo.IdUsuario;
                consulta = consulta.Where(r => r.IdUsuario == idActual);
            }
            string texto = txtBuscar.Text.Trim().ToLower();

            var filtradas = _listaReservas
                .Select(r => new
                {
                    Reserva = r,
                    Paciente = ObtenerNombrePaciente(r.IdUsuario)
                })
                .Where(x =>
                {
                    bool coincideEstado = _estadoFiltro == "Todas" ||
                        x.Reserva.Estado.Equals(
                            _estadoFiltro,
                            StringComparison.OrdinalIgnoreCase);

                    bool coincideTexto = string.IsNullOrEmpty(texto) ||
                        x.Paciente.ToLower().Contains(texto) ||
                        (x.Reserva.NombreServicio ?? string.Empty)
                            .ToLower().Contains(texto);

                    return coincideEstado && coincideTexto;
                })
                .Select(x => new
                {
                    x.Reserva.IdReserva,
                    PacienteTexto = x.Paciente,
                    NombreServicio =
                        !string.IsNullOrWhiteSpace(
                            x.Reserva.NombreServicio)
                            ? x.Reserva.NombreServicio
                            : ObtenerNombreServicio(
                                x.Reserva.IdServicio),
                    FechaHoraTexto =
                        x.Reserva.FechaHora.ToString("dd/MM/yyyy • hh:mm tt"),
                    x.Reserva.Estado
                })
                .ToList();

            dgvReservas.DataSource = filtradas;
            lblContador.Text = $"Mostrando {filtradas.Count} reservas";
        }

        private void ActualizarEstiloFiltros()
        {
            var botones = new Dictionary<string, Guna2Button>
            {
                { "Todas", btnFiltroTodas },
                { "Confirmada", btnFiltroProgramadas },
                { "Reprogramada", btnFiltroReprogramadas },
                { "Cancelada", btnFiltroCanceladas }
            };

            foreach (var par in botones)
            {
                bool activo = par.Key == _estadoFiltro;
                par.Value.FillColor = activo
                    ? EstilosUI.AzulCobalto
                    : Color.White;
                par.Value.ForeColor = activo
                    ? Color.White
                    : Color.FromArgb(70, 80, 95);
                par.Value.BorderThickness = activo ? 0 : 1;
                par.Value.BorderColor = Color.FromArgb(215, 222, 230);
            }
        }

        private void EstablecerModoCreacion()
        {
            _reservaEnEdicion = null;
            _horaSeleccionada = null;

            lblTituloForm.Text = "Agendar / Reprogramar Cita";
            btnGuardar.Text = "Confirmar Reserva";
            dtpFecha.Value = DateTime.Today;

            if (SesionActual.Instancia.EsAdministrador)
            {
                cmbPaciente.Enabled = true;
                if (cmbPaciente.Items.Count > 0)
                    cmbPaciente.SelectedIndex = 0;
            }
            else if (SesionActual.Instancia.UsuarioActivo != null)
            {
                cmbPaciente.SelectedValue =
                    SesionActual.Instancia.UsuarioActivo.IdUsuario;
                cmbPaciente.Enabled = false;
            }

            if (cmbServicio.Items.Count > 0)
            {
                cmbServicio.Enabled = true;
                cmbServicio.SelectedIndex = 0;
            }

            RenderizarHorariosDisponibles();
        }

        private void CargarParaReprogramar(Reserva reserva)
        {
            if (reserva.Estado.Equals(
                "Cancelada", StringComparison.OrdinalIgnoreCase))
            {
                MessageBox.Show(
                    "No se puede reprogramar una cita cancelada.",
                    "Aviso", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            _reservaEnEdicion = reserva;
            lblTituloForm.Text = $"Reprogramar Cita #{reserva.IdReserva}";
            btnGuardar.Text = "Guardar Reprogramación";

            cmbPaciente.SelectedValue = reserva.IdUsuario;
            cmbPaciente.Enabled = false;

            cmbServicio.SelectedValue = reserva.IdServicio;
            cmbServicio.Enabled = false;

            dtpFecha.Value = reserva.FechaHora.Date < DateTime.Today
                ? DateTime.Today
                : reserva.FechaHora.Date;

            _horaSeleccionada = reserva.FechaHora.TimeOfDay;
            RenderizarHorariosDisponibles();
        }

        

        private bool TienePermisoSobreReserva(Reserva reserva)
        {
            if (reserva == null) return false;

            if (reserva.Estado.Equals(
                "Cancelada", StringComparison.OrdinalIgnoreCase))
            {
                MessageBox.Show(
                    "No es posible reprogramar ni cancelar una cita " +
                    "que ya se encuentra cancelada.",
                    "Operación no permitida",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);
                return false;
            }

            if (!SesionActual.Instancia.EsAdministrador &&
                reserva.IdUsuario !=
                    SesionActual.Instancia.UsuarioActivo.IdUsuario)
            {
                MessageBox.Show(
                    "Solo puedes gestionar tus propias reservas.",
                    "Acceso denegado",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
                return false;
            }

            return true;
        }

        private void dgvReservas_CellClick(object sender, 
            DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;

            int idReserva = Convert.ToInt32(
                dgvReservas.Rows[e.RowIndex].Cells["IdReserva"].Value);

            Reserva reserva = _listaReservas
                .FirstOrDefault(r => r.IdReserva == idReserva);

            if (reserva == null) return;

            string colNombre = dgvReservas.Columns[e.ColumnIndex].Name;

            if (colNombre == "ColReprogramar")
            {
                if (!TienePermisoSobreReserva(reserva)) return;
                CargarParaReprogramar(reserva);
            }
            else if (colNombre == "ColCancelar")
            {
                ConfirmarCancelacion(reserva);
            }
        }

        private void NotificarCambioCita(Usuario paciente, string nombreServicio, 
            DateTime fechaHora, string estadoCita)
        {
            if (paciente == null || string.IsNullOrWhiteSpace(paciente.Correo))
                return;

            Task.Run(() =>
            {
                try
                {
                    _emailService.EnviarNotificacionCita(
                        paciente.Correo,
                        paciente.Nombre,
                        nombreServicio,
                        fechaHora,
                        estadoCita);
                }
                catch
                {
                }
            });
        }

        private void btnGuardar_Click(object sender, EventArgs e)
        {
            try
            {
                if (cmbPaciente.SelectedValue == null ||
                    cmbServicio.SelectedValue == null)
                {
                    MessageBox.Show(
                        "Selecciona el paciente y el servicio médico.",
                        "Validación",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Warning);
                    return;
                }

                if (!_horaSeleccionada.HasValue)
                {
                    MessageBox.Show(
                        "Selecciona un bloque horario disponible.",
                        "Validación",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Warning);
                    return;
                }

                DateTime fechaHoraCita =
                    dtpFecha.Value.Date.Add(_horaSeleccionada.Value);

                bool esNueva = _reservaEnEdicion == null;

                if (esNueva)
                {
                    bool esAdmin = SesionActual.Instancia.EsAdministrador;

                    int idUsuario = esAdmin
                        ? Convert.ToInt32(cmbPaciente.SelectedValue)
                        : SesionActual.Instancia.UsuarioActivo.IdUsuario;

                    int idServicio =
                        Convert.ToInt32(cmbServicio.SelectedValue);

                    Usuario paciente = esAdmin
                        ? _listaUsuarios.FirstOrDefault(
                            u => u.IdUsuario == idUsuario)
                        : SesionActual.Instancia.UsuarioActivo;

                    Servicio servicio = _listaServicios
                        .FirstOrDefault(s => s.IdServicio == idServicio);

                    if (servicio == null || !servicio.Estado)
                    {
                        MessageBox.Show(
                            "El servicio seleccionado no está disponible.",
                            "Validación",
                            MessageBoxButtons.OK,
                            MessageBoxIcon.Warning);
                        return;
                    }

                    _reservaService.RegistrarReserva(
                        idUsuario,
                        idServicio,
                        fechaHoraCita,
                        paciente?.Correo,
                        paciente?.Nombre,
                        servicio.Nombre);

                    MessageBox.Show(
                        "Reserva confirmada correctamente.",
                        "Éxito",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Information);
                }
                else
                {
                    if (!TienePermisoSobreReserva(_reservaEnEdicion))
                        return;

                    _reservaService.ReprogramarReserva(
                        _reservaEnEdicion.IdReserva,
                        fechaHoraCita);

                    Usuario paciente = _listaUsuarios?.FirstOrDefault(
                        u => u.IdUsuario == _reservaEnEdicion.IdUsuario)
                        ?? (SesionActual.Instancia.UsuarioActivo?.IdUsuario == _reservaEnEdicion.IdUsuario
                            ? SesionActual.Instancia.UsuarioActivo
                            : null);

                    int idServicio = cmbServicio.SelectedValue != null
                        ? Convert.ToInt32(cmbServicio.SelectedValue)
                        : _reservaEnEdicion.IdServicio;

                    string nombreServicio = _listaServicios?
                        .FirstOrDefault(s => s.IdServicio == idServicio)?.Nombre
                        ?? "Servicio médico";

                    NotificarCambioCita(
                        paciente,
                        nombreServicio,
                        fechaHoraCita,
                        "reprogramada");

                    MessageBox.Show(
                        "Cita reprogramada correctamente.",
                        "Éxito",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Information);
                }

                CargarReservas();
                EstablecerModoCreacion();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Validación",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void ConfirmarCancelacion(Reserva reserva)
        {
            if (!TienePermisoSobreReserva(reserva)) return;

            string nombrePaciente = ObtenerNombrePaciente(reserva.IdUsuario);

            DialogResult respuesta = MessageBox.Show(
                $"¿Deseas cancelar la cita #{reserva.IdReserva} de " +
                $"{nombrePaciente}?",
                "Confirmar Cancelación",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question);

            if (respuesta != DialogResult.Yes) return;

            try
            {
                _reservaService.CancelarReserva(reserva.IdReserva);

                Usuario paciente = _listaUsuarios?.FirstOrDefault(
                    u => u.IdUsuario == reserva.IdUsuario)
                    ?? (SesionActual.Instancia.UsuarioActivo?.IdUsuario == reserva.IdUsuario
                        ? SesionActual.Instancia.UsuarioActivo
                        : null);

                string nombreServicio = _listaServicios?
                    .FirstOrDefault(s => s.IdServicio == reserva.IdServicio)?.Nombre
                    ?? "Servicio médico";

                NotificarCambioCita(
                    paciente,
                    nombreServicio,
                    reserva.FechaHora,
                    "cancelada");

                MessageBox.Show("La cita ha sido cancelada.", "Éxito",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);

                CargarReservas();
                EstablecerModoCreacion();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Error al cancelar",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void cmbServicio_SelectedIndexChanged(
            object sender, EventArgs e)
        {
            RenderizarHorariosDisponibles();
        }

        private void dtpFecha_ValueChanged(object sender, EventArgs e)
        {
            if (_reservaEnEdicion == null)
                _horaSeleccionada = null;

            RenderizarHorariosDisponibles();
        }

        private void btnLimpiar_Click(object sender, EventArgs e)
        {
            EstablecerModoCreacion();
        }

        private void txtBuscar_TextChanged(object sender, EventArgs e)
        {
            FiltrarTabla();
        }

        private void btnFiltroTodas_Click(object sender, EventArgs e)
        {
            _estadoFiltro = "Todas";
            ActualizarEstiloFiltros();
            FiltrarTabla();
        }

        private void btnFiltroProgramadas_Click(object sender, EventArgs e)
        {
            _estadoFiltro = "Confirmada";
            ActualizarEstiloFiltros();
            FiltrarTabla();
        }

        private void btnFiltroReprogramadas_Click(object sender, EventArgs e)
        {
            _estadoFiltro = "Reprogramada";
            ActualizarEstiloFiltros();
            FiltrarTabla();
        }

        private void btnFiltroCanceladas_Click(object sender, EventArgs e)
        {
            _estadoFiltro = "Cancelada";
            ActualizarEstiloFiltros();
            FiltrarTabla();
        }

        private void dgvReservas_DataBindingComplete(object sender, DataGridViewBindingCompleteEventArgs e)
        {
            foreach (DataGridViewColumn col in dgvReservas.Columns)
            {
                if (col.Name == "ID" || col.HeaderText == "ID")
                {
                    col.AutoSizeMode =
                        DataGridViewAutoSizeColumnMode.None;
                    col.Width = 40;
                }
                else if (col.HeaderText == "Estado")
                {
                    col.FillWeight = 80;
                }
                else if (col.HeaderText.Contains("Fecha"))
                {
                    col.FillWeight = 115;
                }
            }
        }
    }
}
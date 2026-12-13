using System;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Linq;
using System.Windows.Forms;
using Guna.UI2.WinForms;
using Prog2.SistemaReservaCitasMedicas.Business;
using Prog2.SistemaReservaCitasMedicas.Core;

namespace Prog2.SistemaReservaCitasMedicas.UI
{
    public partial class FrmReportes : Form
    {
        private readonly ReservaService _reservaService;
        private readonly ServicioService _servicioService;
        private readonly UsuarioService _usuarioService;

        private Dictionary<int, Servicio> _mapaServicios;
        private Dictionary<int, string> _mapaUsuarios;
        private List<FilaReporte> _datosActuales;
        private List<DatoServicio> _datosGrafico;

        public FrmReportes()
        {
            InitializeComponent();
            EstilosUI.AplicarEstilo(this);
            EstilosUI.ConfigurarEncabezadoModulo(
                picIconoModulo, lblTitulo, lblSubtitulo, "reportes");

            _reservaService = new ReservaService();
            _servicioService = new ServicioService();
            _usuarioService = new UsuarioService();
            _datosActuales = new List<FilaReporte>();
            _datosGrafico = new List<DatoServicio>();

            ConfigurarControlesVisuales();
            ConfigurarTabla();
        }

        private class FilaReporte
        {
            public int IdReserva { get; set; }
            public string FechaTexto { get; set; }
            public string Usuario { get; set; }
            public string Servicio { get; set; }
            public string MontoTexto { get; set; }
            public string Estado { get; set; }
        }

        private class DatoServicio
        {
            public string Servicio { get; set; }
            public int Cantidad { get; set; }
        }

        private void ConfigurarControlesVisuales()
        {
            DateTime inicioMes = new DateTime(
                DateTime.Today.Year, DateTime.Today.Month, 1);
            dtpDesde.Value = inicioMes;
            dtpHasta.Value = inicioMes.AddMonths(1).AddDays(-1);

            pnlGrafico.BackColor = Color.White;
            pnlGrafico.Paint += pnlGrafico_Paint;
            pnlGrafico.Resize += (s, e) => pnlGrafico.Invalidate();
        }

        private void ConfigurarTabla()
        {
            dgvReportes.Columns.Clear();
            dgvReportes.AutoGenerateColumns = false;
            dgvReportes.SelectionMode =
                DataGridViewSelectionMode.FullRowSelect;
            dgvReportes.RowTemplate.Height = 36;
            dgvReportes.CellPainting += dgvReportes_CellPainting;

            dgvReportes.Columns.Add(new DataGridViewTextBoxColumn
            {
                Name = "Fecha",
                HeaderText = "Fecha",
                DataPropertyName = "FechaTexto",
                Width = 92
            });
            dgvReportes.Columns.Add(new DataGridViewTextBoxColumn
            {
                Name = "Usuario",
                HeaderText = "Usuario",
                DataPropertyName = "Usuario",
                Width = 154
            });
            dgvReportes.Columns.Add(new DataGridViewTextBoxColumn
            {
                Name = "Servicio",
                HeaderText = "Servicio",
                DataPropertyName = "Servicio",
                Width = 134
            });
            dgvReportes.Columns.Add(new DataGridViewTextBoxColumn
            {
                Name = "Monto",
                HeaderText = "Monto",
                DataPropertyName = "MontoTexto",
                Width = 96
            });
            dgvReportes.Columns.Add(new DataGridViewTextBoxColumn
            {
                Name = "Estado",
                HeaderText = "Estado",
                DataPropertyName = "Estado",
                Width = 98
            });
        }

        private void FrmReportes_Load(object sender, EventArgs e)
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
            CargarCatalogos();
            GenerarReporte();
        }

        private void CargarCatalogos()
        {
            try
            {
                List<Servicio> servicios =
                    _servicioService.ListarActivos();
                List<Usuario> usuarios =
                    _usuarioService.ListarTodos();

                _mapaServicios = servicios
                    .ToDictionary(s => s.IdServicio, s => s);
                _mapaUsuarios = usuarios
                    .ToDictionary(u => u.IdUsuario, u => u.Nombre);

                Usuario activo = SesionActual.Instancia.UsuarioActivo;
                bool esAdmin = SesionActual.Instancia.EsAdministrador;

                var itemsUsuario = new List<Usuario>();
                if (esAdmin)
                {
                    itemsUsuario.Add(new Usuario
                    {
                        IdUsuario = 0,
                        Nombre = "Todos los usuarios"
                    });
                    itemsUsuario.AddRange(usuarios);
                }
                else if (activo != null)
                {
                    itemsUsuario.Add(activo);
                }

                cmbUsuario.DataSource = itemsUsuario;
                cmbUsuario.DisplayMember = "Nombre";
                cmbUsuario.ValueMember = "IdUsuario";
                cmbUsuario.Enabled = esAdmin;

                cmbEstado.Items.Clear();
                cmbEstado.Items.AddRange(new object[]
                {
                    "Todos",
                    "Confirmada",
                    "Programada",
                    "Reprogramada",
                    "Cancelada"
                });
                cmbEstado.SelectedIndex = 0;
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Error al cargar filtros",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void GenerarReporte()
        {
            try
            {
                if (dtpDesde.Value.Date > dtpHasta.Value.Date)
                {
                    MessageBox.Show(
                        "La fecha inicial no puede ser mayor a la final.",
                        "Rango inválido",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Warning);
                    return;
                }

                List<Reserva> reservas = _reservaService
                    .ObtenerReporte(null, null, null, null);

                DateTime inicio = dtpDesde.Value.Date;
                DateTime fin = dtpHasta.Value.Date
                    .AddDays(1).AddTicks(-1);

                reservas = reservas
                    .Where(r => r.FechaHora >= inicio &&
                                r.FechaHora <= fin)
                    .ToList();

                int idUsuarioSel = cmbUsuario.SelectedValue is int id
                    ? id
                    : 0;
                if (idUsuarioSel > 0)
                {
                    reservas = reservas
                        .Where(r => r.IdUsuario == idUsuarioSel)
                        .ToList();
                }

                string estadoSel =
                    cmbEstado.SelectedItem?.ToString() ?? "Todos";
                if (!estadoSel.Equals("Todos",
                    StringComparison.OrdinalIgnoreCase))
                {
                    reservas = reservas
                        .Where(r => r.Estado.Equals(estadoSel,
                            StringComparison.OrdinalIgnoreCase))
                        .ToList();
                }

                _datosActuales = reservas
                    .OrderByDescending(r => r.FechaHora)
                    .Select(CrearFilaReporte)
                    .ToList();

                dgvReportes.DataSource = null;
                dgvReportes.DataSource = _datosActuales;

                ActualizarIndicadores();
                ActualizarGraficoServicios();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Error al generar reporte",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private FilaReporte CrearFilaReporte(Reserva r)
        {
            string usuario = _mapaUsuarios != null &&
                _mapaUsuarios.TryGetValue(
                    r.IdUsuario, out string nomUsr)
                ? nomUsr
                : $"Usuario #{r.IdUsuario}";

            Servicio srv = null;
            if (_mapaServicios != null)
            {
                _mapaServicios.TryGetValue(r.IdServicio, out srv);
            }

            string nombreSrv =
                !string.IsNullOrWhiteSpace(r.NombreServicio)
                    ? r.NombreServicio
                    : (srv != null
                        ? srv.Nombre
                        : $"Servicio #{r.IdServicio}");

            decimal monto = srv != null ? srv.Precio : 0m;

            return new FilaReporte
            {
                IdReserva = r.IdReserva,
                FechaTexto = r.FechaHora.ToString("dd/MM/yyyy"),
                Usuario = usuario,
                Servicio = nombreSrv,
                MontoTexto = $"RD$ {monto:N2}",
                Estado = r.Estado
            };
        }

        private void ActualizarIndicadores()
        {
            int total = _datosActuales.Count;
            int canceladas = _datosActuales.Count(x =>
                x.Estado.Equals(
                    "Cancelada", StringComparison.OrdinalIgnoreCase));
            int completadas = total - canceladas;

            int pctComp = total > 0
                ? (int)Math.Round(completadas * 100.0 / total)
                : 0;
            int pctCanc = total > 0
                ? (int)Math.Round(canceladas * 100.0 / total)
                : 0;

            lblTotalReservas.Text = total.ToString();
            lblCitasCompletadas.Text = $"{completadas} ({pctComp}%)";
            lblCancelaciones.Text = $"{canceladas} ({pctCanc}%)";

            lblResumenReporte.Text = total == 0
                ? "Mostrando 0 registros"
                : $"Mostrando 1-{total} de {total} registros";
        }

        private void ActualizarGraficoServicios()
        {
            _datosGrafico = _datosActuales
                .GroupBy(x => x.Servicio)
                .Select(g => new DatoServicio
                {
                    Servicio = g.Key,
                    Cantidad = g.Count()
                })
                .OrderByDescending(d => d.Cantidad)
                .Take(5)
                .ToList();

            pnlGrafico.Invalidate();
        }

        private void dgvReportes_CellPainting(
            object sender, DataGridViewCellPaintingEventArgs e)
        {
            if (e.RowIndex < 0 ||
                dgvReportes.Columns[e.ColumnIndex].Name != "Estado")
            {
                return;
            }

            e.PaintBackground(e.CellBounds, true);

            string estado = e.Value?.ToString() ?? string.Empty;
            Color fondoPill;
            Color textoPill;

            if (estado.Equals(
                "Cancelada", StringComparison.OrdinalIgnoreCase))
            {
                fondoPill = Color.FromArgb(253, 232, 234);
                textoPill = Color.FromArgb(210, 55, 65);
            }
            else if (estado.Equals("Programada",
                         StringComparison.OrdinalIgnoreCase) ||
                     estado.Equals("Reprogramada",
                         StringComparison.OrdinalIgnoreCase))
            {
                fondoPill = Color.FromArgb(228, 242, 254);
                textoPill = EstilosUI.AzulCobalto;
            }
            else
            {
                fondoPill = Color.FromArgb(226, 246, 235);
                textoPill = Color.FromArgb(25, 135, 84);
            }

            Rectangle rect = new Rectangle(
                e.CellBounds.X + 6,
                e.CellBounds.Y + 7,
                e.CellBounds.Width - 12,
                e.CellBounds.Height - 14);

            e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;

            using (GraphicsPath path = CrearRutaPastilla(rect, 10))
            using (SolidBrush brochaFondo = new SolidBrush(fondoPill))
            {
                e.Graphics.FillPath(brochaFondo, path);
            }

            TextRenderer.DrawText(
                e.Graphics,
                estado,
                new Font("Segoe UI", 8f, FontStyle.Bold),
                rect,
                textoPill,
                TextFormatFlags.HorizontalCenter |
                TextFormatFlags.VerticalCenter);

            e.Handled = true;
        }

        private void pnlGrafico_Paint(object sender, PaintEventArgs e)
        {
            Graphics g = e.Graphics;
            g.SmoothingMode = SmoothingMode.AntiAlias;
            g.Clear(Color.White);

            if (_datosGrafico == null || _datosGrafico.Count == 0)
            {
                using (Font fontVacio = new Font("Segoe UI", 9f))
                {
                    TextRenderer.DrawText(
                        g,
                        "Sin datos de servicios en el rango seleccionado",
                        fontVacio,
                        pnlGrafico.ClientRectangle,
                        EstilosUI.TextoSuave,
                        TextFormatFlags.HorizontalCenter |
                        TextFormatFlags.VerticalCenter);
                }
                return;
            }

            int margenIzq = 122;
            int margenDer = 36;
            int margenSup = 12;
            int margenInf = 28;

            int anchoArea = pnlGrafico.Width - margenIzq - margenDer;
            int altoArea = pnlGrafico.Height - margenSup - margenInf;
            if (anchoArea <= 20 || altoArea <= 20) return;

            int maxCrudo = _datosGrafico.Max(d => d.Cantidad);
            int maxEscala = Math.Max(10,
                (int)Math.Ceiling(maxCrudo / 10.0) * 10);

            using (Pen penEje =
                new Pen(Color.FromArgb(225, 232, 240), 1))
            using (Font fontEje = new Font("Segoe UI", 7.5f))
            using (SolidBrush brushEje =
                new SolidBrush(EstilosUI.TextoSuave))
            {
                int pasos = 5;
                for (int i = 0; i <= pasos; i++)
                {
                    int valorTick = maxEscala * i / pasos;
                    int x = margenIzq + (anchoArea * i / pasos);

                    g.DrawLine(
                        penEje, x, margenSup, x, margenSup + altoArea);

                    string lblTick = valorTick.ToString();
                    SizeF tam = g.MeasureString(lblTick, fontEje);
                    g.DrawString(
                        lblTick,
                        fontEje,
                        brushEje,
                        x - (tam.Width / 2f),
                        margenSup + altoArea + 6);
                }
            }

            int filaAlto = altoArea / _datosGrafico.Count;
            int barraAlto = Math.Min(30, Math.Max(16, filaAlto - 16));

            using (Font fontEtiqueta = new Font("Segoe UI", 8.5f))
            using (Font fontValor =
                new Font("Segoe UI", 8.5f, FontStyle.Bold))
            using (SolidBrush brushTexto =
                new SolidBrush(EstilosUI.TextoOscuro))
            {
                for (int i = 0; i < _datosGrafico.Count; i++)
                {
                    DatoServicio item = _datosGrafico[i];
                    int centroY =
                        margenSup + (filaAlto * i) + (filaAlto / 2);

                    Rectangle rectEtq = new Rectangle(
                        0, centroY - 12, margenIzq - 10, 24);
                    TextRenderer.DrawText(
                        g,
                        item.Servicio,
                        fontEtiqueta,
                        rectEtq,
                        EstilosUI.TextoOscuro,
                        TextFormatFlags.Right |
                        TextFormatFlags.VerticalCenter |
                        TextFormatFlags.EndEllipsis);

                    int anchoBarra = Math.Max(6,
                        (int)((double)item.Cantidad /
                              maxEscala * anchoArea));

                    Rectangle rectBarra = new Rectangle(
                        margenIzq,
                        centroY - (barraAlto / 2),
                        anchoBarra,
                        barraAlto);

                    Color colorBarra = (i % 2 == 0)
                        ? EstilosUI.AzulCobalto
                        : EstilosUI.AzulCeleste;

                    using (GraphicsPath path =
                        CrearRutaBarraDerecha(rectBarra, 6))
                    using (SolidBrush brushBarra =
                        new SolidBrush(colorBarra))
                    {
                        g.FillPath(brushBarra, path);
                    }

                    g.DrawString(
                        item.Cantidad.ToString(),
                        fontValor,
                        brushTexto,
                        rectBarra.Right + 6,
                        centroY - 8);
                }
            }
        }

        private static GraphicsPath CrearRutaPastilla(
            Rectangle r, int radio)
        {
            int d = radio * 2;
            var path = new GraphicsPath();
            path.AddArc(r.X, r.Y, d, d, 180, 90);
            path.AddArc(r.Right - d, r.Y, d, d, 270, 90);
            path.AddArc(r.Right - d, r.Bottom - d, d, d, 0, 90);
            path.AddArc(r.X, r.Bottom - d, d, d, 90, 90);
            path.CloseFigure();
            return path;
        }

        private static GraphicsPath CrearRutaBarraDerecha(
            Rectangle r, int radio)
        {
            int d = Math.Min(radio * 2, Math.Min(r.Width, r.Height));
            var path = new GraphicsPath();
            path.AddLine(r.X, r.Y, r.Right - radio, r.Y);
            path.AddArc(r.Right - d, r.Y, d, d, 270, 90);
            path.AddArc(r.Right - d, r.Bottom - d, d, d, 0, 90);
            path.AddLine(r.Right - radio, r.Bottom, r.X, r.Bottom);
            path.CloseFigure();
            return path;
        }

        private void btnFiltrar_Click(object sender, EventArgs e)
        {
            GenerarReporte();
        }

        private void btnLimpiar_Click(object sender, EventArgs e)
        {
            DateTime inicioMes = new DateTime(
                DateTime.Today.Year, DateTime.Today.Month, 1);
            dtpDesde.Value = inicioMes;
            dtpHasta.Value = inicioMes.AddMonths(1).AddDays(-1);

            if (cmbUsuario.Enabled && cmbUsuario.Items.Count > 0)
            {
                cmbUsuario.SelectedIndex = 0;
            }
            if (cmbEstado.Items.Count > 0)
            {
                cmbEstado.SelectedIndex = 0;
            }

            GenerarReporte();
        }
    }
}
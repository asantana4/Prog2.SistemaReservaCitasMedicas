namespace Prog2.SistemaReservaCitasMedicas.UI
{
    partial class FrmReportes
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle1 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle2 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle3 = new System.Windows.Forms.DataGridViewCellStyle();
            this.lblTitulo = new System.Windows.Forms.Label();
            this.lblSubtitulo = new System.Windows.Forms.Label();
            this.pnlFiltros = new Guna.UI2.WinForms.Guna2Panel();
            this.btnLimpiar = new Guna.UI2.WinForms.Guna2Button();
            this.btnFiltrar = new Guna.UI2.WinForms.Guna2GradientButton();
            this.cmbEstado = new Guna.UI2.WinForms.Guna2ComboBox();
            this.cmbUsuario = new Guna.UI2.WinForms.Guna2ComboBox();
            this.lblEstado = new System.Windows.Forms.Label();
            this.lblUsuario = new System.Windows.Forms.Label();
            this.dtpHasta = new Guna.UI2.WinForms.Guna2DateTimePicker();
            this.lblHasta = new System.Windows.Forms.Label();
            this.dtpDesde = new Guna.UI2.WinForms.Guna2DateTimePicker();
            this.lblDesde = new System.Windows.Forms.Label();
            this.pnlKpi1 = new Guna.UI2.WinForms.Guna2Panel();
            this.lblDetalleKpi1 = new System.Windows.Forms.Label();
            this.lblTotalReservas = new System.Windows.Forms.Label();
            this.lblTituloKpi1 = new System.Windows.Forms.Label();
            this.pnlKpi2 = new Guna.UI2.WinForms.Guna2Panel();
            this.lblDetalleKpi2 = new System.Windows.Forms.Label();
            this.lblCitasCompletadas = new System.Windows.Forms.Label();
            this.lblTituloKpi2 = new System.Windows.Forms.Label();
            this.pnlKpi3 = new Guna.UI2.WinForms.Guna2Panel();
            this.lblDetalleKpi3 = new System.Windows.Forms.Label();
            this.lblCancelaciones = new System.Windows.Forms.Label();
            this.lblTituloKpi3 = new System.Windows.Forms.Label();
            this.pnlUltimasReservas = new Guna.UI2.WinForms.Guna2Panel();
            this.lblResumenReporte = new System.Windows.Forms.Label();
            this.dgvReportes = new Guna.UI2.WinForms.Guna2DataGridView();
            this.lblTituloTabla = new System.Windows.Forms.Label();
            this.pnlReservasServicio = new Guna.UI2.WinForms.Guna2Panel();
            this.pnlGrafico = new System.Windows.Forms.Panel();
            this.lblSubtituloGrafico = new System.Windows.Forms.Label();
            this.lblTituloGrafico = new System.Windows.Forms.Label();
            this.picIconoModulo = new System.Windows.Forms.PictureBox();
            this.pnlFiltros.SuspendLayout();
            this.pnlKpi1.SuspendLayout();
            this.pnlKpi2.SuspendLayout();
            this.pnlKpi3.SuspendLayout();
            this.pnlUltimasReservas.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvReportes)).BeginInit();
            this.pnlReservasServicio.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.picIconoModulo)).BeginInit();
            this.SuspendLayout();
            // 
            // lblTitulo
            // 
            this.lblTitulo.AutoSize = true;
            this.lblTitulo.Font = new System.Drawing.Font("Segoe UI", 15F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblTitulo.Location = new System.Drawing.Point(29, 9);
            this.lblTitulo.Name = "lblTitulo";
            this.lblTitulo.Size = new System.Drawing.Size(281, 35);
            this.lblTitulo.TabIndex = 0;
            this.lblTitulo.Tag = "Titulo";
            this.lblTitulo.Text = "Reportes y Estadísticas";
            // 
            // lblSubtitulo
            // 
            this.lblSubtitulo.AutoSize = true;
            this.lblSubtitulo.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblSubtitulo.Location = new System.Drawing.Point(31, 56);
            this.lblSubtitulo.Name = "lblSubtitulo";
            this.lblSubtitulo.Size = new System.Drawing.Size(418, 20);
            this.lblSubtitulo.TabIndex = 1;
            this.lblSubtitulo.Tag = "Subtitulo";
            this.lblSubtitulo.Text = "Consulta histórica, métricas de ingresos y exportación de citas";
            // 
            // pnlFiltros
            // 
            this.pnlFiltros.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.pnlFiltros.Controls.Add(this.btnLimpiar);
            this.pnlFiltros.Controls.Add(this.btnFiltrar);
            this.pnlFiltros.Controls.Add(this.cmbEstado);
            this.pnlFiltros.Controls.Add(this.cmbUsuario);
            this.pnlFiltros.Controls.Add(this.lblEstado);
            this.pnlFiltros.Controls.Add(this.lblUsuario);
            this.pnlFiltros.Controls.Add(this.dtpHasta);
            this.pnlFiltros.Controls.Add(this.lblHasta);
            this.pnlFiltros.Controls.Add(this.dtpDesde);
            this.pnlFiltros.Controls.Add(this.lblDesde);
            this.pnlFiltros.Location = new System.Drawing.Point(24, 88);
            this.pnlFiltros.Name = "pnlFiltros";
            this.pnlFiltros.Size = new System.Drawing.Size(1032, 92);
            this.pnlFiltros.TabIndex = 2;
            this.pnlFiltros.Tag = "Card";
            // 
            // btnLimpiar
            // 
            this.btnLimpiar.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnLimpiar.DisabledState.BorderColor = System.Drawing.Color.DarkGray;
            this.btnLimpiar.DisabledState.CustomBorderColor = System.Drawing.Color.DarkGray;
            this.btnLimpiar.DisabledState.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(169)))), ((int)(((byte)(169)))), ((int)(((byte)(169)))));
            this.btnLimpiar.DisabledState.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(141)))), ((int)(((byte)(141)))), ((int)(((byte)(141)))));
            this.btnLimpiar.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnLimpiar.ForeColor = System.Drawing.Color.White;
            this.btnLimpiar.Location = new System.Drawing.Point(913, 30);
            this.btnLimpiar.Name = "btnLimpiar";
            this.btnLimpiar.Size = new System.Drawing.Size(100, 36);
            this.btnLimpiar.TabIndex = 12;
            this.btnLimpiar.Tag = "Secundario";
            this.btnLimpiar.Text = "Limpiar";
            this.btnLimpiar.Click += new System.EventHandler(this.btnLimpiar_Click);
            // 
            // btnFiltrar
            // 
            this.btnFiltrar.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnFiltrar.DisabledState.BorderColor = System.Drawing.Color.DarkGray;
            this.btnFiltrar.DisabledState.CustomBorderColor = System.Drawing.Color.DarkGray;
            this.btnFiltrar.DisabledState.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(169)))), ((int)(((byte)(169)))), ((int)(((byte)(169)))));
            this.btnFiltrar.DisabledState.FillColor2 = System.Drawing.Color.FromArgb(((int)(((byte)(169)))), ((int)(((byte)(169)))), ((int)(((byte)(169)))));
            this.btnFiltrar.DisabledState.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(141)))), ((int)(((byte)(141)))), ((int)(((byte)(141)))));
            this.btnFiltrar.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnFiltrar.ForeColor = System.Drawing.Color.White;
            this.btnFiltrar.Location = new System.Drawing.Point(800, 30);
            this.btnFiltrar.Name = "btnFiltrar";
            this.btnFiltrar.Size = new System.Drawing.Size(100, 36);
            this.btnFiltrar.TabIndex = 11;
            this.btnFiltrar.Text = "Filtrar";
            this.btnFiltrar.Click += new System.EventHandler(this.btnFiltrar_Click);
            // 
            // cmbEstado
            // 
            this.cmbEstado.BackColor = System.Drawing.Color.Transparent;
            this.cmbEstado.DrawMode = System.Windows.Forms.DrawMode.OwnerDrawFixed;
            this.cmbEstado.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbEstado.FocusedColor = System.Drawing.Color.FromArgb(((int)(((byte)(94)))), ((int)(((byte)(148)))), ((int)(((byte)(255)))));
            this.cmbEstado.FocusedState.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(94)))), ((int)(((byte)(148)))), ((int)(((byte)(255)))));
            this.cmbEstado.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.cmbEstado.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(68)))), ((int)(((byte)(88)))), ((int)(((byte)(112)))));
            this.cmbEstado.ItemHeight = 30;
            this.cmbEstado.Location = new System.Drawing.Point(619, 30);
            this.cmbEstado.Name = "cmbEstado";
            this.cmbEstado.Size = new System.Drawing.Size(163, 36);
            this.cmbEstado.TabIndex = 10;
            // 
            // cmbUsuario
            // 
            this.cmbUsuario.BackColor = System.Drawing.Color.Transparent;
            this.cmbUsuario.DrawMode = System.Windows.Forms.DrawMode.OwnerDrawFixed;
            this.cmbUsuario.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbUsuario.FocusedColor = System.Drawing.Color.FromArgb(((int)(((byte)(94)))), ((int)(((byte)(148)))), ((int)(((byte)(255)))));
            this.cmbUsuario.FocusedState.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(94)))), ((int)(((byte)(148)))), ((int)(((byte)(255)))));
            this.cmbUsuario.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.cmbUsuario.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(68)))), ((int)(((byte)(88)))), ((int)(((byte)(112)))));
            this.cmbUsuario.ItemHeight = 30;
            this.cmbUsuario.Location = new System.Drawing.Point(382, 30);
            this.cmbUsuario.Name = "cmbUsuario";
            this.cmbUsuario.Size = new System.Drawing.Size(222, 36);
            this.cmbUsuario.TabIndex = 9;
            // 
            // lblEstado
            // 
            this.lblEstado.AutoSize = true;
            this.lblEstado.Font = new System.Drawing.Font("Segoe UI", 7.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblEstado.Location = new System.Drawing.Point(616, 10);
            this.lblEstado.Name = "lblEstado";
            this.lblEstado.Size = new System.Drawing.Size(49, 17);
            this.lblEstado.TabIndex = 8;
            this.lblEstado.Tag = "";
            this.lblEstado.Text = "Estado";
            // 
            // lblUsuario
            // 
            this.lblUsuario.AutoSize = true;
            this.lblUsuario.Font = new System.Drawing.Font("Segoe UI", 7.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblUsuario.Location = new System.Drawing.Point(392, 10);
            this.lblUsuario.Name = "lblUsuario";
            this.lblUsuario.Size = new System.Drawing.Size(55, 17);
            this.lblUsuario.TabIndex = 7;
            this.lblUsuario.Tag = "";
            this.lblUsuario.Text = "Usuario";
            // 
            // dtpHasta
            // 
            this.dtpHasta.Checked = true;
            this.dtpHasta.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.dtpHasta.Format = System.Windows.Forms.DateTimePickerFormat.Short;
            this.dtpHasta.Location = new System.Drawing.Point(203, 30);
            this.dtpHasta.MaxDate = new System.DateTime(9998, 12, 31, 0, 0, 0, 0);
            this.dtpHasta.MinDate = new System.DateTime(1753, 1, 1, 0, 0, 0, 0);
            this.dtpHasta.Name = "dtpHasta";
            this.dtpHasta.Size = new System.Drawing.Size(165, 36);
            this.dtpHasta.TabIndex = 6;
            this.dtpHasta.Value = new System.DateTime(2026, 12, 11, 21, 57, 19, 695);
            // 
            // lblHasta
            // 
            this.lblHasta.AutoSize = true;
            this.lblHasta.Font = new System.Drawing.Font("Segoe UI", 7.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblHasta.Location = new System.Drawing.Point(202, 10);
            this.lblHasta.Name = "lblHasta";
            this.lblHasta.Size = new System.Drawing.Size(43, 17);
            this.lblHasta.TabIndex = 5;
            this.lblHasta.Tag = "";
            this.lblHasta.Text = "Hasta";
            // 
            // dtpDesde
            // 
            this.dtpDesde.Checked = true;
            this.dtpDesde.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.dtpDesde.Format = System.Windows.Forms.DateTimePickerFormat.Short;
            this.dtpDesde.Location = new System.Drawing.Point(21, 30);
            this.dtpDesde.MaxDate = new System.DateTime(9998, 12, 31, 0, 0, 0, 0);
            this.dtpDesde.MinDate = new System.DateTime(1753, 1, 1, 0, 0, 0, 0);
            this.dtpDesde.Name = "dtpDesde";
            this.dtpDesde.Size = new System.Drawing.Size(165, 36);
            this.dtpDesde.TabIndex = 4;
            this.dtpDesde.Value = new System.DateTime(2026, 12, 11, 21, 57, 19, 695);
            // 
            // lblDesde
            // 
            this.lblDesde.AutoSize = true;
            this.lblDesde.Font = new System.Drawing.Font("Segoe UI", 7.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblDesde.Location = new System.Drawing.Point(18, 10);
            this.lblDesde.Name = "lblDesde";
            this.lblDesde.Size = new System.Drawing.Size(46, 17);
            this.lblDesde.TabIndex = 3;
            this.lblDesde.Tag = "";
            this.lblDesde.Text = "Desde";
            // 
            // pnlKpi1
            // 
            this.pnlKpi1.Controls.Add(this.lblDetalleKpi1);
            this.pnlKpi1.Controls.Add(this.lblTotalReservas);
            this.pnlKpi1.Controls.Add(this.lblTituloKpi1);
            this.pnlKpi1.Location = new System.Drawing.Point(24, 197);
            this.pnlKpi1.Name = "pnlKpi1";
            this.pnlKpi1.Size = new System.Drawing.Size(332, 102);
            this.pnlKpi1.TabIndex = 3;
            this.pnlKpi1.Tag = "Card";
            // 
            // lblDetalleKpi1
            // 
            this.lblDetalleKpi1.AutoSize = true;
            this.lblDetalleKpi1.Font = new System.Drawing.Font("Segoe UI", 7.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblDetalleKpi1.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(25)))), ((int)(((byte)(135)))), ((int)(((byte)(84)))));
            this.lblDetalleKpi1.Location = new System.Drawing.Point(32, 81);
            this.lblDetalleKpi1.Name = "lblDetalleKpi1";
            this.lblDetalleKpi1.Size = new System.Drawing.Size(167, 17);
            this.lblDetalleKpi1.TabIndex = 15;
            this.lblDetalleKpi1.Tag = "";
            this.lblDetalleKpi1.Text = "En el período seleccionado";
            // 
            // lblTotalReservas
            // 
            this.lblTotalReservas.AutoSize = true;
            this.lblTotalReservas.Font = new System.Drawing.Font("Segoe UI", 19.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblTotalReservas.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(45)))), ((int)(((byte)(55)))), ((int)(((byte)(70)))));
            this.lblTotalReservas.Location = new System.Drawing.Point(27, 35);
            this.lblTotalReservas.Name = "lblTotalReservas";
            this.lblTotalReservas.Size = new System.Drawing.Size(39, 45);
            this.lblTotalReservas.TabIndex = 14;
            this.lblTotalReservas.Tag = "";
            this.lblTotalReservas.Text = "0";
            // 
            // lblTituloKpi1
            // 
            this.lblTituloKpi1.AutoSize = true;
            this.lblTituloKpi1.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblTituloKpi1.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(45)))), ((int)(((byte)(55)))), ((int)(((byte)(70)))));
            this.lblTituloKpi1.Location = new System.Drawing.Point(31, 15);
            this.lblTituloKpi1.Name = "lblTituloKpi1";
            this.lblTituloKpi1.Size = new System.Drawing.Size(111, 20);
            this.lblTituloKpi1.TabIndex = 13;
            this.lblTituloKpi1.Tag = "";
            this.lblTituloKpi1.Text = "Total Reservas";
            // 
            // pnlKpi2
            // 
            this.pnlKpi2.Controls.Add(this.lblDetalleKpi2);
            this.pnlKpi2.Controls.Add(this.lblCitasCompletadas);
            this.pnlKpi2.Controls.Add(this.lblTituloKpi2);
            this.pnlKpi2.Location = new System.Drawing.Point(375, 197);
            this.pnlKpi2.Name = "pnlKpi2";
            this.pnlKpi2.Size = new System.Drawing.Size(332, 102);
            this.pnlKpi2.TabIndex = 4;
            this.pnlKpi2.Tag = "Card";
            // 
            // lblDetalleKpi2
            // 
            this.lblDetalleKpi2.AutoSize = true;
            this.lblDetalleKpi2.Font = new System.Drawing.Font("Segoe UI", 7.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblDetalleKpi2.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(25)))), ((int)(((byte)(135)))), ((int)(((byte)(84)))));
            this.lblDetalleKpi2.Location = new System.Drawing.Point(57, 81);
            this.lblDetalleKpi2.Name = "lblDetalleKpi2";
            this.lblDetalleKpi2.Size = new System.Drawing.Size(114, 17);
            this.lblDetalleKpi2.TabIndex = 17;
            this.lblDetalleKpi2.Tag = "";
            this.lblDetalleKpi2.Text = "Dentro de la meta";
            // 
            // lblCitasCompletadas
            // 
            this.lblCitasCompletadas.AutoSize = true;
            this.lblCitasCompletadas.Font = new System.Drawing.Font("Segoe UI", 19.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblCitasCompletadas.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(45)))), ((int)(((byte)(55)))), ((int)(((byte)(70)))));
            this.lblCitasCompletadas.Location = new System.Drawing.Point(52, 35);
            this.lblCitasCompletadas.Name = "lblCitasCompletadas";
            this.lblCitasCompletadas.Size = new System.Drawing.Size(120, 45);
            this.lblCitasCompletadas.TabIndex = 16;
            this.lblCitasCompletadas.Tag = "";
            this.lblCitasCompletadas.Text = "0 (0%)";
            // 
            // lblTituloKpi2
            // 
            this.lblTituloKpi2.AutoSize = true;
            this.lblTituloKpi2.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblTituloKpi2.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(45)))), ((int)(((byte)(55)))), ((int)(((byte)(70)))));
            this.lblTituloKpi2.Location = new System.Drawing.Point(56, 15);
            this.lblTituloKpi2.Name = "lblTituloKpi2";
            this.lblTituloKpi2.Size = new System.Drawing.Size(138, 20);
            this.lblTituloKpi2.TabIndex = 15;
            this.lblTituloKpi2.Tag = "";
            this.lblTituloKpi2.Text = "Citas Completadas";
            // 
            // pnlKpi3
            // 
            this.pnlKpi3.Controls.Add(this.lblDetalleKpi3);
            this.pnlKpi3.Controls.Add(this.lblCancelaciones);
            this.pnlKpi3.Controls.Add(this.lblTituloKpi3);
            this.pnlKpi3.Location = new System.Drawing.Point(722, 197);
            this.pnlKpi3.Name = "pnlKpi3";
            this.pnlKpi3.Size = new System.Drawing.Size(332, 102);
            this.pnlKpi3.TabIndex = 4;
            this.pnlKpi3.Tag = "Card";
            // 
            // lblDetalleKpi3
            // 
            this.lblDetalleKpi3.AutoSize = true;
            this.lblDetalleKpi3.Font = new System.Drawing.Font("Segoe UI", 7.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblDetalleKpi3.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(25)))), ((int)(((byte)(135)))), ((int)(((byte)(84)))));
            this.lblDetalleKpi3.Location = new System.Drawing.Point(54, 81);
            this.lblDetalleKpi3.Name = "lblDetalleKpi3";
            this.lblDetalleKpi3.Size = new System.Drawing.Size(175, 17);
            this.lblDetalleKpi3.TabIndex = 16;
            this.lblDetalleKpi3.Tag = "";
            this.lblDetalleKpi3.Text = "Citas canceladas en el rango";
            // 
            // lblCancelaciones
            // 
            this.lblCancelaciones.AutoSize = true;
            this.lblCancelaciones.Font = new System.Drawing.Font("Segoe UI", 19.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblCancelaciones.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(45)))), ((int)(((byte)(55)))), ((int)(((byte)(70)))));
            this.lblCancelaciones.Location = new System.Drawing.Point(49, 35);
            this.lblCancelaciones.Name = "lblCancelaciones";
            this.lblCancelaciones.Size = new System.Drawing.Size(120, 45);
            this.lblCancelaciones.TabIndex = 15;
            this.lblCancelaciones.Tag = "";
            this.lblCancelaciones.Text = "0 (0%)";
            // 
            // lblTituloKpi3
            // 
            this.lblTituloKpi3.AutoSize = true;
            this.lblTituloKpi3.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblTituloKpi3.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(45)))), ((int)(((byte)(55)))), ((int)(((byte)(70)))));
            this.lblTituloKpi3.Location = new System.Drawing.Point(53, 15);
            this.lblTituloKpi3.Name = "lblTituloKpi3";
            this.lblTituloKpi3.Size = new System.Drawing.Size(106, 20);
            this.lblTituloKpi3.TabIndex = 14;
            this.lblTituloKpi3.Tag = "";
            this.lblTituloKpi3.Text = "Cancelaciones";
            // 
            // pnlUltimasReservas
            // 
            this.pnlUltimasReservas.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left)));
            this.pnlUltimasReservas.Controls.Add(this.lblResumenReporte);
            this.pnlUltimasReservas.Controls.Add(this.dgvReportes);
            this.pnlUltimasReservas.Controls.Add(this.lblTituloTabla);
            this.pnlUltimasReservas.Location = new System.Drawing.Point(24, 316);
            this.pnlUltimasReservas.Name = "pnlUltimasReservas";
            this.pnlUltimasReservas.Size = new System.Drawing.Size(614, 431);
            this.pnlUltimasReservas.TabIndex = 5;
            this.pnlUltimasReservas.Tag = "Card";
            // 
            // lblResumenReporte
            // 
            this.lblResumenReporte.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)));
            this.lblResumenReporte.AutoSize = true;
            this.lblResumenReporte.Font = new System.Drawing.Font("Segoe UI", 7.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblResumenReporte.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(120)))), ((int)(((byte)(130)))), ((int)(((byte)(145)))));
            this.lblResumenReporte.Location = new System.Drawing.Point(15, 395);
            this.lblResumenReporte.Name = "lblResumenReporte";
            this.lblResumenReporte.Size = new System.Drawing.Size(140, 17);
            this.lblResumenReporte.TabIndex = 16;
            this.lblResumenReporte.Tag = "";
            this.lblResumenReporte.Text = "Mostrando 0 registros";
            // 
            // dgvReportes
            // 
            this.dgvReportes.AllowUserToAddRows = false;
            dataGridViewCellStyle1.BackColor = System.Drawing.Color.White;
            this.dgvReportes.AlternatingRowsDefaultCellStyle = dataGridViewCellStyle1;
            this.dgvReportes.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            dataGridViewCellStyle2.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle2.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(100)))), ((int)(((byte)(88)))), ((int)(((byte)(255)))));
            dataGridViewCellStyle2.Font = new System.Drawing.Font("Microsoft Sans Serif", 7.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            dataGridViewCellStyle2.ForeColor = System.Drawing.Color.White;
            dataGridViewCellStyle2.SelectionBackColor = System.Drawing.SystemColors.Highlight;
            dataGridViewCellStyle2.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
            dataGridViewCellStyle2.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
            this.dgvReportes.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle2;
            this.dgvReportes.ColumnHeadersHeight = 4;
            this.dgvReportes.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.EnableResizing;
            dataGridViewCellStyle3.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle3.BackColor = System.Drawing.Color.White;
            dataGridViewCellStyle3.Font = new System.Drawing.Font("Microsoft Sans Serif", 7.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            dataGridViewCellStyle3.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(71)))), ((int)(((byte)(69)))), ((int)(((byte)(94)))));
            dataGridViewCellStyle3.SelectionBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(231)))), ((int)(((byte)(229)))), ((int)(((byte)(255)))));
            dataGridViewCellStyle3.SelectionForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(71)))), ((int)(((byte)(69)))), ((int)(((byte)(94)))));
            dataGridViewCellStyle3.WrapMode = System.Windows.Forms.DataGridViewTriState.False;
            this.dgvReportes.DefaultCellStyle = dataGridViewCellStyle3;
            this.dgvReportes.GridColor = System.Drawing.Color.FromArgb(((int)(((byte)(231)))), ((int)(((byte)(229)))), ((int)(((byte)(255)))));
            this.dgvReportes.Location = new System.Drawing.Point(18, 69);
            this.dgvReportes.Name = "dgvReportes";
            this.dgvReportes.ReadOnly = true;
            this.dgvReportes.RowHeadersVisible = false;
            this.dgvReportes.RowHeadersWidth = 51;
            this.dgvReportes.RowTemplate.Height = 24;
            this.dgvReportes.Size = new System.Drawing.Size(578, 319);
            this.dgvReportes.TabIndex = 19;
            this.dgvReportes.ThemeStyle.AlternatingRowsStyle.BackColor = System.Drawing.Color.White;
            this.dgvReportes.ThemeStyle.HeaderStyle.Font = new System.Drawing.Font("Microsoft Sans Serif", 7.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.dgvReportes.ThemeStyle.HeaderStyle.Height = 4;
            this.dgvReportes.ThemeStyle.ReadOnly = true;
            this.dgvReportes.ThemeStyle.RowsStyle.Font = new System.Drawing.Font("Microsoft Sans Serif", 7.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.dgvReportes.ThemeStyle.RowsStyle.Height = 24;
            // 
            // lblTituloTabla
            // 
            this.lblTituloTabla.AutoSize = true;
            this.lblTituloTabla.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblTituloTabla.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(38)))), ((int)(((byte)(88)))), ((int)(((byte)(166)))));
            this.lblTituloTabla.Location = new System.Drawing.Point(7, 16);
            this.lblTituloTabla.Name = "lblTituloTabla";
            this.lblTituloTabla.Size = new System.Drawing.Size(174, 28);
            this.lblTituloTabla.TabIndex = 18;
            this.lblTituloTabla.Tag = "";
            this.lblTituloTabla.Text = "Últimas Reservas";
            // 
            // pnlReservasServicio
            // 
            this.pnlReservasServicio.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.pnlReservasServicio.Controls.Add(this.pnlGrafico);
            this.pnlReservasServicio.Controls.Add(this.lblSubtituloGrafico);
            this.pnlReservasServicio.Controls.Add(this.lblTituloGrafico);
            this.pnlReservasServicio.Location = new System.Drawing.Point(656, 316);
            this.pnlReservasServicio.Name = "pnlReservasServicio";
            this.pnlReservasServicio.Size = new System.Drawing.Size(398, 431);
            this.pnlReservasServicio.TabIndex = 6;
            this.pnlReservasServicio.Tag = "Card";
            // 
            // pnlGrafico
            // 
            this.pnlGrafico.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.pnlGrafico.BackColor = System.Drawing.Color.White;
            this.pnlGrafico.Location = new System.Drawing.Point(17, 83);
            this.pnlGrafico.Name = "pnlGrafico";
            this.pnlGrafico.Size = new System.Drawing.Size(364, 305);
            this.pnlGrafico.TabIndex = 22;
            // 
            // lblSubtituloGrafico
            // 
            this.lblSubtituloGrafico.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)));
            this.lblSubtituloGrafico.AutoSize = true;
            this.lblSubtituloGrafico.Font = new System.Drawing.Font("Segoe UI", 7.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblSubtituloGrafico.ForeColor = System.Drawing.Color.DimGray;
            this.lblSubtituloGrafico.Location = new System.Drawing.Point(18, 61);
            this.lblSubtituloGrafico.Name = "lblSubtituloGrafico";
            this.lblSubtituloGrafico.Size = new System.Drawing.Size(211, 17);
            this.lblSubtituloGrafico.TabIndex = 21;
            this.lblSubtituloGrafico.Tag = "";
            this.lblSubtituloGrafico.Text = "Cantidad de citas por especialidad";
            // 
            // lblTituloGrafico
            // 
            this.lblTituloGrafico.AutoSize = true;
            this.lblTituloGrafico.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblTituloGrafico.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(38)))), ((int)(((byte)(88)))), ((int)(((byte)(166)))));
            this.lblTituloGrafico.Location = new System.Drawing.Point(16, 16);
            this.lblTituloGrafico.Name = "lblTituloGrafico";
            this.lblTituloGrafico.Size = new System.Drawing.Size(216, 28);
            this.lblTituloGrafico.TabIndex = 20;
            this.lblTituloGrafico.Tag = "";
            this.lblTituloGrafico.Text = "Reservas por Servicio";
            // 
            // picIconoModulo
            // 
            this.picIconoModulo.Location = new System.Drawing.Point(-12, 3);
            this.picIconoModulo.Name = "picIconoModulo";
            this.picIconoModulo.Size = new System.Drawing.Size(100, 50);
            this.picIconoModulo.TabIndex = 7;
            this.picIconoModulo.TabStop = false;
            // 
            // FrmReportes
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(120F, 120F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Dpi;
            this.ClientSize = new System.Drawing.Size(1080, 763);
            this.Controls.Add(this.picIconoModulo);
            this.Controls.Add(this.pnlReservasServicio);
            this.Controls.Add(this.pnlUltimasReservas);
            this.Controls.Add(this.pnlKpi2);
            this.Controls.Add(this.pnlKpi3);
            this.Controls.Add(this.pnlKpi1);
            this.Controls.Add(this.pnlFiltros);
            this.Controls.Add(this.lblSubtitulo);
            this.Controls.Add(this.lblTitulo);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
            this.Name = "FrmReportes";
            this.Text = "FrmReportes";
            this.Load += new System.EventHandler(this.FrmReportes_Load);
            this.pnlFiltros.ResumeLayout(false);
            this.pnlFiltros.PerformLayout();
            this.pnlKpi1.ResumeLayout(false);
            this.pnlKpi1.PerformLayout();
            this.pnlKpi2.ResumeLayout(false);
            this.pnlKpi2.PerformLayout();
            this.pnlKpi3.ResumeLayout(false);
            this.pnlKpi3.PerformLayout();
            this.pnlUltimasReservas.ResumeLayout(false);
            this.pnlUltimasReservas.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvReportes)).EndInit();
            this.pnlReservasServicio.ResumeLayout(false);
            this.pnlReservasServicio.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.picIconoModulo)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label lblTitulo;
        private System.Windows.Forms.Label lblSubtitulo;
        private Guna.UI2.WinForms.Guna2Panel pnlFiltros;
        private System.Windows.Forms.Label lblDesde;
        private Guna.UI2.WinForms.Guna2DateTimePicker dtpDesde;
        private Guna.UI2.WinForms.Guna2DateTimePicker dtpHasta;
        private System.Windows.Forms.Label lblHasta;
        private System.Windows.Forms.Label lblEstado;
        private System.Windows.Forms.Label lblUsuario;
        private Guna.UI2.WinForms.Guna2ComboBox cmbUsuario;
        private Guna.UI2.WinForms.Guna2ComboBox cmbEstado;
        private Guna.UI2.WinForms.Guna2Button btnLimpiar;
        private Guna.UI2.WinForms.Guna2GradientButton btnFiltrar;
        private Guna.UI2.WinForms.Guna2Panel pnlKpi1;
        private Guna.UI2.WinForms.Guna2Panel pnlKpi2;
        private Guna.UI2.WinForms.Guna2Panel pnlKpi3;
        private System.Windows.Forms.Label lblTituloKpi1;
        private System.Windows.Forms.Label lblTotalReservas;
        private System.Windows.Forms.Label lblTituloKpi2;
        private System.Windows.Forms.Label lblTituloKpi3;
        private System.Windows.Forms.Label lblCitasCompletadas;
        private System.Windows.Forms.Label lblCancelaciones;
        private System.Windows.Forms.Label lblDetalleKpi1;
        private System.Windows.Forms.Label lblDetalleKpi2;
        private System.Windows.Forms.Label lblDetalleKpi3;
        private Guna.UI2.WinForms.Guna2Panel pnlUltimasReservas;
        private Guna.UI2.WinForms.Guna2Panel pnlReservasServicio;
        private System.Windows.Forms.Label lblTituloTabla;
        private Guna.UI2.WinForms.Guna2DataGridView dgvReportes;
        private System.Windows.Forms.Label lblResumenReporte;
        private System.Windows.Forms.Label lblTituloGrafico;
        private System.Windows.Forms.Label lblSubtituloGrafico;
        private System.Windows.Forms.Panel pnlGrafico;
        private System.Windows.Forms.PictureBox picIconoModulo;
    }
}
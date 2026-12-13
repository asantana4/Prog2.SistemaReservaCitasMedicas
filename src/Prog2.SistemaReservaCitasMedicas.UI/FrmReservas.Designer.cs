namespace Prog2.SistemaReservaCitasMedicas.UI
{
    partial class FrmReservas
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
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle4 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle5 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle6 = new System.Windows.Forms.DataGridViewCellStyle();
            this.lblTitulo = new System.Windows.Forms.Label();
            this.lblSubtitulo = new System.Windows.Forms.Label();
            this.pnlFormulario = new Guna.UI2.WinForms.Guna2Panel();
            this.btnLimpiar = new Guna.UI2.WinForms.Guna2Button();
            this.btnGuardar = new Guna.UI2.WinForms.Guna2GradientButton();
            this.btnEstadoDisp = new Guna.UI2.WinForms.Guna2Button();
            this.flpHorarios = new System.Windows.Forms.FlowLayoutPanel();
            this.lblHorarios = new System.Windows.Forms.Label();
            this.dtpFecha = new Guna.UI2.WinForms.Guna2DateTimePicker();
            this.lblFecha = new System.Windows.Forms.Label();
            this.cmbServicio = new Guna.UI2.WinForms.Guna2ComboBox();
            this.lblServicio = new System.Windows.Forms.Label();
            this.cmbPaciente = new Guna.UI2.WinForms.Guna2ComboBox();
            this.lblPaciente = new System.Windows.Forms.Label();
            this.lblSubtituloForm = new System.Windows.Forms.Label();
            this.lblTituloForm = new System.Windows.Forms.Label();
            this.pnlLista = new Guna.UI2.WinForms.Guna2Panel();
            this.lblContador = new System.Windows.Forms.Label();
            this.dgvReservas = new Guna.UI2.WinForms.Guna2DataGridView();
            this.btnFiltroReprogramadas = new Guna.UI2.WinForms.Guna2Button();
            this.btnFiltroCanceladas = new Guna.UI2.WinForms.Guna2Button();
            this.btnFiltroProgramadas = new Guna.UI2.WinForms.Guna2Button();
            this.btnFiltroTodas = new Guna.UI2.WinForms.Guna2Button();
            this.txtBuscar = new Guna.UI2.WinForms.Guna2TextBox();
            this.lblSubtituloLista = new System.Windows.Forms.Label();
            this.lblTituloLista = new System.Windows.Forms.Label();
            this.picIconoModulo = new System.Windows.Forms.PictureBox();
            this.pnlFormulario.SuspendLayout();
            this.pnlLista.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvReservas)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.picIconoModulo)).BeginInit();
            this.SuspendLayout();
            // 
            // lblTitulo
            // 
            this.lblTitulo.AutoSize = true;
            this.lblTitulo.Font = new System.Drawing.Font("Segoe UI", 19.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblTitulo.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(38)))), ((int)(((byte)(88)))), ((int)(((byte)(166)))));
            this.lblTitulo.Location = new System.Drawing.Point(20, 20);
            this.lblTitulo.Name = "lblTitulo";
            this.lblTitulo.Size = new System.Drawing.Size(270, 45);
            this.lblTitulo.TabIndex = 0;
            this.lblTitulo.Tag = "Titulo";
            this.lblTitulo.Text = "Gestión de Citas";
            // 
            // lblSubtitulo
            // 
            this.lblSubtitulo.AutoSize = true;
            this.lblSubtitulo.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblSubtitulo.ForeColor = System.Drawing.Color.Gray;
            this.lblSubtitulo.Location = new System.Drawing.Point(25, 66);
            this.lblSubtitulo.Name = "lblSubtitulo";
            this.lblSubtitulo.Size = new System.Drawing.Size(374, 18);
            this.lblSubtitulo.TabIndex = 2;
            this.lblSubtitulo.Tag = "";
            this.lblSubtitulo.Text = "Programación, disponibilidad y control de citas médicas";
            // 
            // pnlFormulario
            // 
            this.pnlFormulario.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left)));
            this.pnlFormulario.Controls.Add(this.btnLimpiar);
            this.pnlFormulario.Controls.Add(this.btnGuardar);
            this.pnlFormulario.Controls.Add(this.btnEstadoDisp);
            this.pnlFormulario.Controls.Add(this.flpHorarios);
            this.pnlFormulario.Controls.Add(this.lblHorarios);
            this.pnlFormulario.Controls.Add(this.dtpFecha);
            this.pnlFormulario.Controls.Add(this.lblFecha);
            this.pnlFormulario.Controls.Add(this.cmbServicio);
            this.pnlFormulario.Controls.Add(this.lblServicio);
            this.pnlFormulario.Controls.Add(this.cmbPaciente);
            this.pnlFormulario.Controls.Add(this.lblPaciente);
            this.pnlFormulario.Controls.Add(this.lblSubtituloForm);
            this.pnlFormulario.Controls.Add(this.lblTituloForm);
            this.pnlFormulario.Location = new System.Drawing.Point(28, 108);
            this.pnlFormulario.Name = "pnlFormulario";
            this.pnlFormulario.Size = new System.Drawing.Size(376, 690);
            this.pnlFormulario.TabIndex = 3;
            this.pnlFormulario.Tag = "Card";
            // 
            // btnLimpiar
            // 
            this.btnLimpiar.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)));
            this.btnLimpiar.BorderRadius = 13;
            this.btnLimpiar.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnLimpiar.DisabledState.BorderColor = System.Drawing.Color.DarkGray;
            this.btnLimpiar.DisabledState.CustomBorderColor = System.Drawing.Color.DarkGray;
            this.btnLimpiar.DisabledState.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(169)))), ((int)(((byte)(169)))), ((int)(((byte)(169)))));
            this.btnLimpiar.DisabledState.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(141)))), ((int)(((byte)(141)))), ((int)(((byte)(141)))));
            this.btnLimpiar.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(225)))), ((int)(((byte)(247)))), ((int)(((byte)(232)))));
            this.btnLimpiar.Font = new System.Drawing.Font("Segoe UI", 7.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnLimpiar.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(25)))), ((int)(((byte)(135)))), ((int)(((byte)(84)))));
            this.btnLimpiar.Location = new System.Drawing.Point(31, 633);
            this.btnLimpiar.Name = "btnLimpiar";
            this.btnLimpiar.Size = new System.Drawing.Size(328, 34);
            this.btnLimpiar.TabIndex = 17;
            this.btnLimpiar.Tag = "Secundario";
            this.btnLimpiar.Text = "Limpiar";
            this.btnLimpiar.Click += new System.EventHandler(this.btnLimpiar_Click);
            // 
            // btnGuardar
            // 
            this.btnGuardar.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)));
            this.btnGuardar.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnGuardar.DisabledState.BorderColor = System.Drawing.Color.DarkGray;
            this.btnGuardar.DisabledState.CustomBorderColor = System.Drawing.Color.DarkGray;
            this.btnGuardar.DisabledState.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(169)))), ((int)(((byte)(169)))), ((int)(((byte)(169)))));
            this.btnGuardar.DisabledState.FillColor2 = System.Drawing.Color.FromArgb(((int)(((byte)(169)))), ((int)(((byte)(169)))), ((int)(((byte)(169)))));
            this.btnGuardar.DisabledState.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(141)))), ((int)(((byte)(141)))), ((int)(((byte)(141)))));
            this.btnGuardar.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.btnGuardar.ForeColor = System.Drawing.Color.White;
            this.btnGuardar.Location = new System.Drawing.Point(31, 589);
            this.btnGuardar.Name = "btnGuardar";
            this.btnGuardar.Size = new System.Drawing.Size(328, 36);
            this.btnGuardar.TabIndex = 16;
            this.btnGuardar.Text = "Confirmar Reserva";
            this.btnGuardar.Click += new System.EventHandler(this.btnGuardar_Click);
            // 
            // btnEstadoDisp
            // 
            this.btnEstadoDisp.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)));
            this.btnEstadoDisp.BorderRadius = 13;
            this.btnEstadoDisp.DisabledState.BorderColor = System.Drawing.Color.DarkGray;
            this.btnEstadoDisp.DisabledState.CustomBorderColor = System.Drawing.Color.DarkGray;
            this.btnEstadoDisp.DisabledState.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(169)))), ((int)(((byte)(169)))), ((int)(((byte)(169)))));
            this.btnEstadoDisp.DisabledState.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(141)))), ((int)(((byte)(141)))), ((int)(((byte)(141)))));
            this.btnEstadoDisp.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(225)))), ((int)(((byte)(247)))), ((int)(((byte)(232)))));
            this.btnEstadoDisp.Font = new System.Drawing.Font("Segoe UI", 7.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnEstadoDisp.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(25)))), ((int)(((byte)(135)))), ((int)(((byte)(84)))));
            this.btnEstadoDisp.Location = new System.Drawing.Point(27, 518);
            this.btnEstadoDisp.Name = "btnEstadoDisp";
            this.btnEstadoDisp.Size = new System.Drawing.Size(245, 24);
            this.btnEstadoDisp.TabIndex = 15;
            this.btnEstadoDisp.Text = "● Selecciona un horario";
            // 
            // flpHorarios
            // 
            this.flpHorarios.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left)));
            this.flpHorarios.AutoScroll = true;
            this.flpHorarios.BackColor = System.Drawing.Color.White;
            this.flpHorarios.Location = new System.Drawing.Point(27, 355);
            this.flpHorarios.Name = "flpHorarios";
            this.flpHorarios.Size = new System.Drawing.Size(332, 158);
            this.flpHorarios.TabIndex = 14;
            // 
            // lblHorarios
            // 
            this.lblHorarios.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left)));
            this.lblHorarios.AutoSize = true;
            this.lblHorarios.Font = new System.Drawing.Font("Segoe UI Semibold", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblHorarios.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(51)))), ((int)(((byte)(51)))), ((int)(((byte)(51)))));
            this.lblHorarios.Location = new System.Drawing.Point(27, 332);
            this.lblHorarios.Name = "lblHorarios";
            this.lblHorarios.Size = new System.Drawing.Size(151, 20);
            this.lblHorarios.TabIndex = 13;
            this.lblHorarios.Tag = "";
            this.lblHorarios.Text = "Horarios Disponibles";
            // 
            // dtpFecha
            // 
            this.dtpFecha.BorderRadius = 10;
            this.dtpFecha.Checked = true;
            this.dtpFecha.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.dtpFecha.Format = System.Windows.Forms.DateTimePickerFormat.Short;
            this.dtpFecha.Location = new System.Drawing.Point(28, 278);
            this.dtpFecha.MaxDate = new System.DateTime(9998, 12, 31, 0, 0, 0, 0);
            this.dtpFecha.MinDate = new System.DateTime(1753, 1, 1, 0, 0, 0, 0);
            this.dtpFecha.Name = "dtpFecha";
            this.dtpFecha.Size = new System.Drawing.Size(328, 36);
            this.dtpFecha.TabIndex = 12;
            this.dtpFecha.Value = new System.DateTime(2026, 12, 11, 16, 17, 59, 248);
            this.dtpFecha.ValueChanged += new System.EventHandler(this.dtpFecha_ValueChanged);
            // 
            // lblFecha
            // 
            this.lblFecha.AutoSize = true;
            this.lblFecha.Font = new System.Drawing.Font("Segoe UI Semibold", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblFecha.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(51)))), ((int)(((byte)(51)))), ((int)(((byte)(51)))));
            this.lblFecha.Location = new System.Drawing.Point(27, 255);
            this.lblFecha.Name = "lblFecha";
            this.lblFecha.Size = new System.Drawing.Size(114, 20);
            this.lblFecha.TabIndex = 11;
            this.lblFecha.Tag = "";
            this.lblFecha.Text = "Fecha de la cita";
            // 
            // cmbServicio
            // 
            this.cmbServicio.BackColor = System.Drawing.Color.Transparent;
            this.cmbServicio.DrawMode = System.Windows.Forms.DrawMode.OwnerDrawFixed;
            this.cmbServicio.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbServicio.FocusedColor = System.Drawing.Color.FromArgb(((int)(((byte)(94)))), ((int)(((byte)(148)))), ((int)(((byte)(255)))));
            this.cmbServicio.FocusedState.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(94)))), ((int)(((byte)(148)))), ((int)(((byte)(255)))));
            this.cmbServicio.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.cmbServicio.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(68)))), ((int)(((byte)(88)))), ((int)(((byte)(112)))));
            this.cmbServicio.ItemHeight = 30;
            this.cmbServicio.Location = new System.Drawing.Point(27, 197);
            this.cmbServicio.Name = "cmbServicio";
            this.cmbServicio.Size = new System.Drawing.Size(328, 36);
            this.cmbServicio.TabIndex = 10;
            this.cmbServicio.SelectedIndexChanged += new System.EventHandler(this.cmbServicio_SelectedIndexChanged);
            // 
            // lblServicio
            // 
            this.lblServicio.AutoSize = true;
            this.lblServicio.Font = new System.Drawing.Font("Segoe UI Semibold", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblServicio.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(51)))), ((int)(((byte)(51)))), ((int)(((byte)(51)))));
            this.lblServicio.Location = new System.Drawing.Point(27, 174);
            this.lblServicio.Name = "lblServicio";
            this.lblServicio.Size = new System.Drawing.Size(119, 20);
            this.lblServicio.TabIndex = 9;
            this.lblServicio.Tag = "";
            this.lblServicio.Text = "Servicio Médico";
            // 
            // cmbPaciente
            // 
            this.cmbPaciente.BackColor = System.Drawing.Color.Transparent;
            this.cmbPaciente.DrawMode = System.Windows.Forms.DrawMode.OwnerDrawFixed;
            this.cmbPaciente.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbPaciente.FocusedColor = System.Drawing.Color.FromArgb(((int)(((byte)(94)))), ((int)(((byte)(148)))), ((int)(((byte)(255)))));
            this.cmbPaciente.FocusedState.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(94)))), ((int)(((byte)(148)))), ((int)(((byte)(255)))));
            this.cmbPaciente.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.cmbPaciente.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(68)))), ((int)(((byte)(88)))), ((int)(((byte)(112)))));
            this.cmbPaciente.ItemHeight = 30;
            this.cmbPaciente.Location = new System.Drawing.Point(27, 118);
            this.cmbPaciente.Name = "cmbPaciente";
            this.cmbPaciente.Size = new System.Drawing.Size(328, 36);
            this.cmbPaciente.TabIndex = 8;
            // 
            // lblPaciente
            // 
            this.lblPaciente.AutoSize = true;
            this.lblPaciente.Font = new System.Drawing.Font("Segoe UI Semibold", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblPaciente.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(51)))), ((int)(((byte)(51)))), ((int)(((byte)(51)))));
            this.lblPaciente.Location = new System.Drawing.Point(27, 95);
            this.lblPaciente.Name = "lblPaciente";
            this.lblPaciente.Size = new System.Drawing.Size(128, 20);
            this.lblPaciente.TabIndex = 7;
            this.lblPaciente.Tag = "";
            this.lblPaciente.Text = "Paciente / Cliente";
            // 
            // lblSubtituloForm
            // 
            this.lblSubtituloForm.AutoSize = true;
            this.lblSubtituloForm.Font = new System.Drawing.Font("Segoe UI", 7.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblSubtituloForm.ForeColor = System.Drawing.Color.Gray;
            this.lblSubtituloForm.Location = new System.Drawing.Point(25, 50);
            this.lblSubtituloForm.Name = "lblSubtituloForm";
            this.lblSubtituloForm.Size = new System.Drawing.Size(260, 17);
            this.lblSubtituloForm.TabIndex = 6;
            this.lblSubtituloForm.Tag = "";
            this.lblSubtituloForm.Text = "Datos de la consulta y selección de horario";
            // 
            // lblTituloForm
            // 
            this.lblTituloForm.AutoSize = true;
            this.lblTituloForm.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblTituloForm.ForeColor = System.Drawing.Color.Black;
            this.lblTituloForm.Location = new System.Drawing.Point(23, 19);
            this.lblTituloForm.Name = "lblTituloForm";
            this.lblTituloForm.Size = new System.Drawing.Size(280, 28);
            this.lblTituloForm.TabIndex = 5;
            this.lblTituloForm.Tag = "";
            this.lblTituloForm.Text = "Agendar / Reprogramar Cita";
            // 
            // pnlLista
            // 
            this.pnlLista.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.pnlLista.Controls.Add(this.lblContador);
            this.pnlLista.Controls.Add(this.dgvReservas);
            this.pnlLista.Controls.Add(this.btnFiltroReprogramadas);
            this.pnlLista.Controls.Add(this.btnFiltroCanceladas);
            this.pnlLista.Controls.Add(this.btnFiltroProgramadas);
            this.pnlLista.Controls.Add(this.btnFiltroTodas);
            this.pnlLista.Controls.Add(this.txtBuscar);
            this.pnlLista.Controls.Add(this.lblSubtituloLista);
            this.pnlLista.Controls.Add(this.lblTituloLista);
            this.pnlLista.Location = new System.Drawing.Point(422, 108);
            this.pnlLista.Name = "pnlLista";
            this.pnlLista.Size = new System.Drawing.Size(835, 690);
            this.pnlLista.TabIndex = 4;
            this.pnlLista.Tag = "Card";
            // 
            // lblContador
            // 
            this.lblContador.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)));
            this.lblContador.AutoSize = true;
            this.lblContador.Font = new System.Drawing.Font("Segoe UI", 7.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblContador.ForeColor = System.Drawing.Color.Gray;
            this.lblContador.Location = new System.Drawing.Point(33, 664);
            this.lblContador.Name = "lblContador";
            this.lblContador.Size = new System.Drawing.Size(137, 17);
            this.lblContador.TabIndex = 18;
            this.lblContador.Tag = "";
            this.lblContador.Text = "Mostrando 0 reservas";
            // 
            // dgvReservas
            // 
            this.dgvReservas.AllowUserToAddRows = false;
            dataGridViewCellStyle4.BackColor = System.Drawing.Color.White;
            this.dgvReservas.AlternatingRowsDefaultCellStyle = dataGridViewCellStyle4;
            this.dgvReservas.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            dataGridViewCellStyle5.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle5.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(100)))), ((int)(((byte)(88)))), ((int)(((byte)(255)))));
            dataGridViewCellStyle5.Font = new System.Drawing.Font("Microsoft Sans Serif", 7.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            dataGridViewCellStyle5.ForeColor = System.Drawing.Color.White;
            dataGridViewCellStyle5.SelectionBackColor = System.Drawing.SystemColors.Highlight;
            dataGridViewCellStyle5.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
            dataGridViewCellStyle5.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
            this.dgvReservas.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle5;
            this.dgvReservas.ColumnHeadersHeight = 4;
            this.dgvReservas.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.EnableResizing;
            dataGridViewCellStyle6.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle6.BackColor = System.Drawing.Color.White;
            dataGridViewCellStyle6.Font = new System.Drawing.Font("Microsoft Sans Serif", 7.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            dataGridViewCellStyle6.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(71)))), ((int)(((byte)(69)))), ((int)(((byte)(94)))));
            dataGridViewCellStyle6.SelectionBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(231)))), ((int)(((byte)(229)))), ((int)(((byte)(255)))));
            dataGridViewCellStyle6.SelectionForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(71)))), ((int)(((byte)(69)))), ((int)(((byte)(94)))));
            dataGridViewCellStyle6.WrapMode = System.Windows.Forms.DataGridViewTriState.False;
            this.dgvReservas.DefaultCellStyle = dataGridViewCellStyle6;
            this.dgvReservas.GridColor = System.Drawing.Color.FromArgb(((int)(((byte)(231)))), ((int)(((byte)(229)))), ((int)(((byte)(255)))));
            this.dgvReservas.Location = new System.Drawing.Point(21, 145);
            this.dgvReservas.Name = "dgvReservas";
            this.dgvReservas.ReadOnly = true;
            this.dgvReservas.RowHeadersVisible = false;
            this.dgvReservas.RowHeadersWidth = 51;
            this.dgvReservas.RowTemplate.Height = 24;
            this.dgvReservas.Size = new System.Drawing.Size(795, 518);
            this.dgvReservas.TabIndex = 22;
            this.dgvReservas.ThemeStyle.AlternatingRowsStyle.BackColor = System.Drawing.Color.White;
            this.dgvReservas.ThemeStyle.HeaderStyle.Font = new System.Drawing.Font("Microsoft Sans Serif", 7.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.dgvReservas.ThemeStyle.HeaderStyle.Height = 4;
            this.dgvReservas.ThemeStyle.ReadOnly = true;
            this.dgvReservas.ThemeStyle.RowsStyle.Font = new System.Drawing.Font("Microsoft Sans Serif", 7.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.dgvReservas.ThemeStyle.RowsStyle.Height = 24;
            this.dgvReservas.CellClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dgvReservas_CellClick);
            this.dgvReservas.DataBindingComplete += new System.Windows.Forms.DataGridViewBindingCompleteEventHandler(this.dgvReservas_DataBindingComplete);
            // 
            // btnFiltroReprogramadas
            // 
            this.btnFiltroReprogramadas.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.btnFiltroReprogramadas.BorderRadius = 16;
            this.btnFiltroReprogramadas.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnFiltroReprogramadas.DisabledState.BorderColor = System.Drawing.Color.DarkGray;
            this.btnFiltroReprogramadas.DisabledState.CustomBorderColor = System.Drawing.Color.DarkGray;
            this.btnFiltroReprogramadas.DisabledState.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(169)))), ((int)(((byte)(169)))), ((int)(((byte)(169)))));
            this.btnFiltroReprogramadas.DisabledState.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(141)))), ((int)(((byte)(141)))), ((int)(((byte)(141)))));
            this.btnFiltroReprogramadas.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(225)))), ((int)(((byte)(247)))), ((int)(((byte)(232)))));
            this.btnFiltroReprogramadas.Font = new System.Drawing.Font("Segoe UI Semibold", 7.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnFiltroReprogramadas.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(25)))), ((int)(((byte)(135)))), ((int)(((byte)(84)))));
            this.btnFiltroReprogramadas.Location = new System.Drawing.Point(547, 95);
            this.btnFiltroReprogramadas.Name = "btnFiltroReprogramadas";
            this.btnFiltroReprogramadas.Size = new System.Drawing.Size(140, 32);
            this.btnFiltroReprogramadas.TabIndex = 21;
            this.btnFiltroReprogramadas.Text = "Reprogramadas";
            this.btnFiltroReprogramadas.Click += new System.EventHandler(this.btnFiltroReprogramadas_Click);
            // 
            // btnFiltroCanceladas
            // 
            this.btnFiltroCanceladas.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.btnFiltroCanceladas.BorderRadius = 16;
            this.btnFiltroCanceladas.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnFiltroCanceladas.DisabledState.BorderColor = System.Drawing.Color.DarkGray;
            this.btnFiltroCanceladas.DisabledState.CustomBorderColor = System.Drawing.Color.DarkGray;
            this.btnFiltroCanceladas.DisabledState.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(169)))), ((int)(((byte)(169)))), ((int)(((byte)(169)))));
            this.btnFiltroCanceladas.DisabledState.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(141)))), ((int)(((byte)(141)))), ((int)(((byte)(141)))));
            this.btnFiltroCanceladas.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(225)))), ((int)(((byte)(247)))), ((int)(((byte)(232)))));
            this.btnFiltroCanceladas.Font = new System.Drawing.Font("Segoe UI Semibold", 7.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnFiltroCanceladas.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(25)))), ((int)(((byte)(135)))), ((int)(((byte)(84)))));
            this.btnFiltroCanceladas.Location = new System.Drawing.Point(693, 95);
            this.btnFiltroCanceladas.Name = "btnFiltroCanceladas";
            this.btnFiltroCanceladas.Size = new System.Drawing.Size(114, 32);
            this.btnFiltroCanceladas.TabIndex = 20;
            this.btnFiltroCanceladas.Text = "Canceladas";
            this.btnFiltroCanceladas.Click += new System.EventHandler(this.btnFiltroCanceladas_Click);
            // 
            // btnFiltroProgramadas
            // 
            this.btnFiltroProgramadas.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.btnFiltroProgramadas.BorderRadius = 16;
            this.btnFiltroProgramadas.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnFiltroProgramadas.DisabledState.BorderColor = System.Drawing.Color.DarkGray;
            this.btnFiltroProgramadas.DisabledState.CustomBorderColor = System.Drawing.Color.DarkGray;
            this.btnFiltroProgramadas.DisabledState.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(169)))), ((int)(((byte)(169)))), ((int)(((byte)(169)))));
            this.btnFiltroProgramadas.DisabledState.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(141)))), ((int)(((byte)(141)))), ((int)(((byte)(141)))));
            this.btnFiltroProgramadas.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(225)))), ((int)(((byte)(247)))), ((int)(((byte)(232)))));
            this.btnFiltroProgramadas.Font = new System.Drawing.Font("Segoe UI Semibold", 7.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnFiltroProgramadas.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(25)))), ((int)(((byte)(135)))), ((int)(((byte)(84)))));
            this.btnFiltroProgramadas.Location = new System.Drawing.Point(415, 95);
            this.btnFiltroProgramadas.Name = "btnFiltroProgramadas";
            this.btnFiltroProgramadas.Size = new System.Drawing.Size(126, 32);
            this.btnFiltroProgramadas.TabIndex = 19;
            this.btnFiltroProgramadas.Text = "Programadas";
            this.btnFiltroProgramadas.Click += new System.EventHandler(this.btnFiltroProgramadas_Click);
            // 
            // btnFiltroTodas
            // 
            this.btnFiltroTodas.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.btnFiltroTodas.BorderRadius = 16;
            this.btnFiltroTodas.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnFiltroTodas.DisabledState.BorderColor = System.Drawing.Color.DarkGray;
            this.btnFiltroTodas.DisabledState.CustomBorderColor = System.Drawing.Color.DarkGray;
            this.btnFiltroTodas.DisabledState.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(169)))), ((int)(((byte)(169)))), ((int)(((byte)(169)))));
            this.btnFiltroTodas.DisabledState.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(141)))), ((int)(((byte)(141)))), ((int)(((byte)(141)))));
            this.btnFiltroTodas.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(225)))), ((int)(((byte)(247)))), ((int)(((byte)(232)))));
            this.btnFiltroTodas.Font = new System.Drawing.Font("Segoe UI Semibold", 7.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnFiltroTodas.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(25)))), ((int)(((byte)(135)))), ((int)(((byte)(84)))));
            this.btnFiltroTodas.Location = new System.Drawing.Point(337, 95);
            this.btnFiltroTodas.Name = "btnFiltroTodas";
            this.btnFiltroTodas.Size = new System.Drawing.Size(72, 32);
            this.btnFiltroTodas.TabIndex = 18;
            this.btnFiltroTodas.Text = "Todas";
            this.btnFiltroTodas.Click += new System.EventHandler(this.btnFiltroTodas_Click);
            // 
            // txtBuscar
            // 
            this.txtBuscar.Cursor = System.Windows.Forms.Cursors.IBeam;
            this.txtBuscar.DefaultText = "";
            this.txtBuscar.DisabledState.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(208)))), ((int)(((byte)(208)))), ((int)(((byte)(208)))));
            this.txtBuscar.DisabledState.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(226)))), ((int)(((byte)(226)))), ((int)(((byte)(226)))));
            this.txtBuscar.DisabledState.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(138)))), ((int)(((byte)(138)))), ((int)(((byte)(138)))));
            this.txtBuscar.DisabledState.PlaceholderForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(138)))), ((int)(((byte)(138)))), ((int)(((byte)(138)))));
            this.txtBuscar.FocusedState.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(94)))), ((int)(((byte)(148)))), ((int)(((byte)(255)))));
            this.txtBuscar.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.txtBuscar.HoverState.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(94)))), ((int)(((byte)(148)))), ((int)(((byte)(255)))));
            this.txtBuscar.Location = new System.Drawing.Point(21, 95);
            this.txtBuscar.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.txtBuscar.Name = "txtBuscar";
            this.txtBuscar.PlaceholderText = "Buscar paciente o servicio...";
            this.txtBuscar.SelectedText = "";
            this.txtBuscar.Size = new System.Drawing.Size(268, 34);
            this.txtBuscar.TabIndex = 10;
            this.txtBuscar.TextChanged += new System.EventHandler(this.txtBuscar_TextChanged);
            // 
            // lblSubtituloLista
            // 
            this.lblSubtituloLista.AutoSize = true;
            this.lblSubtituloLista.Font = new System.Drawing.Font("Segoe UI", 7.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblSubtituloLista.ForeColor = System.Drawing.Color.Gray;
            this.lblSubtituloLista.Location = new System.Drawing.Point(25, 51);
            this.lblSubtituloLista.Name = "lblSubtituloLista";
            this.lblSubtituloLista.Size = new System.Drawing.Size(243, 17);
            this.lblSubtituloLista.TabIndex = 9;
            this.lblSubtituloLista.Tag = "";
            this.lblSubtituloLista.Text = "Listado y estado actual de citas médicas";
            // 
            // lblTituloLista
            // 
            this.lblTituloLista.AutoSize = true;
            this.lblTituloLista.Font = new System.Drawing.Font("Segoe UI", 13.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblTituloLista.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(51)))), ((int)(((byte)(51)))), ((int)(((byte)(51)))));
            this.lblTituloLista.Location = new System.Drawing.Point(23, 18);
            this.lblTituloLista.Name = "lblTituloLista";
            this.lblTituloLista.Size = new System.Drawing.Size(249, 30);
            this.lblTituloLista.TabIndex = 8;
            this.lblTituloLista.Tag = "";
            this.lblTituloLista.Text = "Reservas Programadas";
            // 
            // picIconoModulo
            // 
            this.picIconoModulo.Location = new System.Drawing.Point(-1, 13);
            this.picIconoModulo.Name = "picIconoModulo";
            this.picIconoModulo.Size = new System.Drawing.Size(30, 50);
            this.picIconoModulo.TabIndex = 6;
            this.picIconoModulo.TabStop = false;
            // 
            // FrmReservas
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(120F, 120F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Dpi;
            this.ClientSize = new System.Drawing.Size(1282, 810);
            this.Controls.Add(this.picIconoModulo);
            this.Controls.Add(this.pnlLista);
            this.Controls.Add(this.pnlFormulario);
            this.Controls.Add(this.lblSubtitulo);
            this.Controls.Add(this.lblTitulo);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
            this.Name = "FrmReservas";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "FrmReservas";
            this.Load += new System.EventHandler(this.FrmReservas_Load);
            this.pnlFormulario.ResumeLayout(false);
            this.pnlFormulario.PerformLayout();
            this.pnlLista.ResumeLayout(false);
            this.pnlLista.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvReservas)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.picIconoModulo)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label lblTitulo;
        private System.Windows.Forms.Label lblSubtitulo;
        private Guna.UI2.WinForms.Guna2Panel pnlFormulario;
        private Guna.UI2.WinForms.Guna2Panel pnlLista;
        private System.Windows.Forms.Label lblSubtituloForm;
        private System.Windows.Forms.Label lblTituloForm;
        private System.Windows.Forms.Label lblPaciente;
        private System.Windows.Forms.Label lblServicio;
        private Guna.UI2.WinForms.Guna2ComboBox cmbPaciente;
        private System.Windows.Forms.FlowLayoutPanel flpHorarios;
        private System.Windows.Forms.Label lblHorarios;
        private Guna.UI2.WinForms.Guna2DateTimePicker dtpFecha;
        private System.Windows.Forms.Label lblFecha;
        private Guna.UI2.WinForms.Guna2ComboBox cmbServicio;
        private Guna.UI2.WinForms.Guna2Button btnEstadoDisp;
        private Guna.UI2.WinForms.Guna2GradientButton btnGuardar;
        private Guna.UI2.WinForms.Guna2Button btnLimpiar;
        private System.Windows.Forms.Label lblSubtituloLista;
        private System.Windows.Forms.Label lblTituloLista;
        private Guna.UI2.WinForms.Guna2Button btnFiltroTodas;
        private Guna.UI2.WinForms.Guna2TextBox txtBuscar;
        private Guna.UI2.WinForms.Guna2Button btnFiltroReprogramadas;
        private Guna.UI2.WinForms.Guna2Button btnFiltroCanceladas;
        private Guna.UI2.WinForms.Guna2Button btnFiltroProgramadas;
        private Guna.UI2.WinForms.Guna2DataGridView dgvReservas;
        private System.Windows.Forms.Label lblContador;
        private System.Windows.Forms.PictureBox picIconoModulo;
    }
}
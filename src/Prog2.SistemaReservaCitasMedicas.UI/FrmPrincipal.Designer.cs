namespace Prog2.SistemaReservaCitasMedicas.UI
{
    partial class FrmPrincipal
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(FrmPrincipal));
            this.panelMenu = new Guna.UI2.WinForms.Guna2Panel();
            this.picLogoClinica = new System.Windows.Forms.PictureBox();
            this.pnlDivisorBotones = new System.Windows.Forms.Panel();
            this.pnlDivisorMenu = new System.Windows.Forms.Panel();
            this.btnReportes = new Guna.UI2.WinForms.Guna2GradientButton();
            this.btnCerrarSesion = new Guna.UI2.WinForms.Guna2GradientButton();
            this.btnUsuarios = new Guna.UI2.WinForms.Guna2GradientButton();
            this.btnServicios = new Guna.UI2.WinForms.Guna2GradientButton();
            this.btnReservas = new Guna.UI2.WinForms.Guna2GradientButton();
            this.lblClinica = new System.Windows.Forms.Label();
            this.pnlPerfilUsuario = new Guna.UI2.WinForms.Guna2Panel();
            this.lblNombreUsuario = new System.Windows.Forms.Label();
            this.btnRolBadge = new Guna.UI2.WinForms.Guna2Button();
            this.btnInicialesAvatar = new Guna.UI2.WinForms.Guna2CircleButton();
            this.guna2Panel1 = new Guna.UI2.WinForms.Guna2Panel();
            this.panelContenedor = new Guna.UI2.WinForms.Guna2Panel();
            this.panelMenu.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.picLogoClinica)).BeginInit();
            this.pnlPerfilUsuario.SuspendLayout();
            this.guna2Panel1.SuspendLayout();
            this.SuspendLayout();
            // 
            // panelMenu
            // 
            this.panelMenu.Controls.Add(this.guna2Panel1);
            this.panelMenu.Controls.Add(this.pnlPerfilUsuario);
            this.panelMenu.Controls.Add(this.pnlDivisorBotones);
            this.panelMenu.Controls.Add(this.pnlDivisorMenu);
            this.panelMenu.Controls.Add(this.btnReportes);
            this.panelMenu.Controls.Add(this.btnCerrarSesion);
            this.panelMenu.Controls.Add(this.btnUsuarios);
            this.panelMenu.Controls.Add(this.btnServicios);
            this.panelMenu.Controls.Add(this.btnReservas);
            this.panelMenu.Dock = System.Windows.Forms.DockStyle.Left;
            this.panelMenu.Location = new System.Drawing.Point(0, 0);
            this.panelMenu.Name = "panelMenu";
            this.panelMenu.Size = new System.Drawing.Size(275, 756);
            this.panelMenu.TabIndex = 0;
            this.panelMenu.Tag = "Sidebar";
            // 
            // picLogoClinica
            // 
            this.picLogoClinica.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.picLogoClinica.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(235)))), ((int)(((byte)(247)))), ((int)(((byte)(254)))));
            this.picLogoClinica.Image = ((System.Drawing.Image)(resources.GetObject("picLogoClinica.Image")));
            this.picLogoClinica.Location = new System.Drawing.Point(2, 21);
            this.picLogoClinica.Name = "picLogoClinica";
            this.picLogoClinica.Size = new System.Drawing.Size(62, 55);
            this.picLogoClinica.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.picLogoClinica.TabIndex = 8;
            this.picLogoClinica.TabStop = false;
            // 
            // pnlDivisorBotones
            // 
            this.pnlDivisorBotones.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)));
            this.pnlDivisorBotones.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(205)))), ((int)(((byte)(222)))), ((int)(((byte)(238)))));
            this.pnlDivisorBotones.Location = new System.Drawing.Point(16, 663);
            this.pnlDivisorBotones.Name = "pnlDivisorBotones";
            this.pnlDivisorBotones.Size = new System.Drawing.Size(240, 1);
            this.pnlDivisorBotones.TabIndex = 1;
            // 
            // pnlDivisorMenu
            // 
            this.pnlDivisorMenu.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left)));
            this.pnlDivisorMenu.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(205)))), ((int)(((byte)(222)))), ((int)(((byte)(238)))));
            this.pnlDivisorMenu.Location = new System.Drawing.Point(268, 22);
            this.pnlDivisorMenu.Name = "pnlDivisorMenu";
            this.pnlDivisorMenu.Size = new System.Drawing.Size(1, 620);
            this.pnlDivisorMenu.TabIndex = 0;
            // 
            // btnReportes
            // 
            this.btnReportes.DisabledState.BorderColor = System.Drawing.Color.DarkGray;
            this.btnReportes.DisabledState.CustomBorderColor = System.Drawing.Color.DarkGray;
            this.btnReportes.DisabledState.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(169)))), ((int)(((byte)(169)))), ((int)(((byte)(169)))));
            this.btnReportes.DisabledState.FillColor2 = System.Drawing.Color.FromArgb(((int)(((byte)(169)))), ((int)(((byte)(169)))), ((int)(((byte)(169)))));
            this.btnReportes.DisabledState.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(141)))), ((int)(((byte)(141)))), ((int)(((byte)(141)))));
            this.btnReportes.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.btnReportes.ForeColor = System.Drawing.Color.White;
            this.btnReportes.ImageAlign = System.Windows.Forms.HorizontalAlignment.Left;
            this.btnReportes.ImageOffset = new System.Drawing.Point(16, 0);
            this.btnReportes.ImageSize = new System.Drawing.Size(18, 18);
            this.btnReportes.Location = new System.Drawing.Point(31, 499);
            this.btnReportes.Name = "btnReportes";
            this.btnReportes.Size = new System.Drawing.Size(204, 44);
            this.btnReportes.TabIndex = 7;
            this.btnReportes.Tag = "Menu";
            this.btnReportes.Text = "Reportes";
            this.btnReportes.TextAlign = System.Windows.Forms.HorizontalAlignment.Left;
            this.btnReportes.TextOffset = new System.Drawing.Point(16, 0);
            this.btnReportes.Click += new System.EventHandler(this.btnReportes_Click);
            // 
            // btnCerrarSesion
            // 
            this.btnCerrarSesion.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)));
            this.btnCerrarSesion.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnCerrarSesion.DisabledState.BorderColor = System.Drawing.Color.DarkGray;
            this.btnCerrarSesion.DisabledState.CustomBorderColor = System.Drawing.Color.DarkGray;
            this.btnCerrarSesion.DisabledState.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(169)))), ((int)(((byte)(169)))), ((int)(((byte)(169)))));
            this.btnCerrarSesion.DisabledState.FillColor2 = System.Drawing.Color.FromArgb(((int)(((byte)(169)))), ((int)(((byte)(169)))), ((int)(((byte)(169)))));
            this.btnCerrarSesion.DisabledState.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(141)))), ((int)(((byte)(141)))), ((int)(((byte)(141)))));
            this.btnCerrarSesion.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(220)))), ((int)(((byte)(53)))), ((int)(((byte)(69)))));
            this.btnCerrarSesion.FillColor2 = System.Drawing.Color.FromArgb(((int)(((byte)(195)))), ((int)(((byte)(40)))), ((int)(((byte)(55)))));
            this.btnCerrarSesion.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.btnCerrarSesion.ForeColor = System.Drawing.Color.White;
            this.btnCerrarSesion.ImageAlign = System.Windows.Forms.HorizontalAlignment.Left;
            this.btnCerrarSesion.ImageOffset = new System.Drawing.Point(16, 0);
            this.btnCerrarSesion.ImageSize = new System.Drawing.Size(18, 18);
            this.btnCerrarSesion.Location = new System.Drawing.Point(31, 692);
            this.btnCerrarSesion.Name = "btnCerrarSesion";
            this.btnCerrarSesion.Size = new System.Drawing.Size(204, 44);
            this.btnCerrarSesion.TabIndex = 6;
            this.btnCerrarSesion.Tag = "IgnorarEstilo";
            this.btnCerrarSesion.Text = "Cerrar Sesión";
            this.btnCerrarSesion.TextAlign = System.Windows.Forms.HorizontalAlignment.Left;
            this.btnCerrarSesion.TextOffset = new System.Drawing.Point(16, 0);
            this.btnCerrarSesion.Click += new System.EventHandler(this.btnCerrarSesión_Click);
            // 
            // btnUsuarios
            // 
            this.btnUsuarios.DisabledState.BorderColor = System.Drawing.Color.DarkGray;
            this.btnUsuarios.DisabledState.CustomBorderColor = System.Drawing.Color.DarkGray;
            this.btnUsuarios.DisabledState.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(169)))), ((int)(((byte)(169)))), ((int)(((byte)(169)))));
            this.btnUsuarios.DisabledState.FillColor2 = System.Drawing.Color.FromArgb(((int)(((byte)(169)))), ((int)(((byte)(169)))), ((int)(((byte)(169)))));
            this.btnUsuarios.DisabledState.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(141)))), ((int)(((byte)(141)))), ((int)(((byte)(141)))));
            this.btnUsuarios.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.btnUsuarios.ForeColor = System.Drawing.Color.White;
            this.btnUsuarios.ImageAlign = System.Windows.Forms.HorizontalAlignment.Left;
            this.btnUsuarios.ImageOffset = new System.Drawing.Point(16, 0);
            this.btnUsuarios.ImageSize = new System.Drawing.Size(18, 18);
            this.btnUsuarios.Location = new System.Drawing.Point(31, 439);
            this.btnUsuarios.Name = "btnUsuarios";
            this.btnUsuarios.Size = new System.Drawing.Size(204, 44);
            this.btnUsuarios.TabIndex = 5;
            this.btnUsuarios.Tag = "Menu";
            this.btnUsuarios.Text = "Usuarios";
            this.btnUsuarios.TextAlign = System.Windows.Forms.HorizontalAlignment.Left;
            this.btnUsuarios.TextOffset = new System.Drawing.Point(16, 0);
            this.btnUsuarios.Click += new System.EventHandler(this.btnUsuarios_Click);
            // 
            // btnServicios
            // 
            this.btnServicios.DisabledState.BorderColor = System.Drawing.Color.DarkGray;
            this.btnServicios.DisabledState.CustomBorderColor = System.Drawing.Color.DarkGray;
            this.btnServicios.DisabledState.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(169)))), ((int)(((byte)(169)))), ((int)(((byte)(169)))));
            this.btnServicios.DisabledState.FillColor2 = System.Drawing.Color.FromArgb(((int)(((byte)(169)))), ((int)(((byte)(169)))), ((int)(((byte)(169)))));
            this.btnServicios.DisabledState.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(141)))), ((int)(((byte)(141)))), ((int)(((byte)(141)))));
            this.btnServicios.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.btnServicios.ForeColor = System.Drawing.Color.White;
            this.btnServicios.ImageAlign = System.Windows.Forms.HorizontalAlignment.Left;
            this.btnServicios.ImageOffset = new System.Drawing.Point(16, 0);
            this.btnServicios.ImageSize = new System.Drawing.Size(18, 18);
            this.btnServicios.Location = new System.Drawing.Point(31, 379);
            this.btnServicios.Name = "btnServicios";
            this.btnServicios.Size = new System.Drawing.Size(204, 44);
            this.btnServicios.TabIndex = 4;
            this.btnServicios.Tag = "Menu";
            this.btnServicios.Text = "Servicios Médicos";
            this.btnServicios.TextAlign = System.Windows.Forms.HorizontalAlignment.Left;
            this.btnServicios.TextOffset = new System.Drawing.Point(16, 0);
            this.btnServicios.Click += new System.EventHandler(this.btnServicios_Click);
            // 
            // btnReservas
            // 
            this.btnReservas.DisabledState.BorderColor = System.Drawing.Color.DarkGray;
            this.btnReservas.DisabledState.CustomBorderColor = System.Drawing.Color.DarkGray;
            this.btnReservas.DisabledState.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(169)))), ((int)(((byte)(169)))), ((int)(((byte)(169)))));
            this.btnReservas.DisabledState.FillColor2 = System.Drawing.Color.FromArgb(((int)(((byte)(169)))), ((int)(((byte)(169)))), ((int)(((byte)(169)))));
            this.btnReservas.DisabledState.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(141)))), ((int)(((byte)(141)))), ((int)(((byte)(141)))));
            this.btnReservas.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.btnReservas.ForeColor = System.Drawing.Color.White;
            this.btnReservas.ImageAlign = System.Windows.Forms.HorizontalAlignment.Left;
            this.btnReservas.ImageOffset = new System.Drawing.Point(16, 0);
            this.btnReservas.ImageSize = new System.Drawing.Size(18, 18);
            this.btnReservas.Location = new System.Drawing.Point(31, 319);
            this.btnReservas.Name = "btnReservas";
            this.btnReservas.Size = new System.Drawing.Size(204, 44);
            this.btnReservas.TabIndex = 3;
            this.btnReservas.Tag = "Menu";
            this.btnReservas.Text = "Gestión de Citas";
            this.btnReservas.TextAlign = System.Windows.Forms.HorizontalAlignment.Left;
            this.btnReservas.TextOffset = new System.Drawing.Point(16, 0);
            this.btnReservas.Click += new System.EventHandler(this.btnReservas_Click);
            // 
            // lblClinica
            // 
            this.lblClinica.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.lblClinica.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(235)))), ((int)(((byte)(247)))), ((int)(((byte)(254)))));
            this.lblClinica.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblClinica.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(38)))), ((int)(((byte)(88)))), ((int)(((byte)(166)))));
            this.lblClinica.Location = new System.Drawing.Point(61, 12);
            this.lblClinica.Name = "lblClinica";
            this.lblClinica.Size = new System.Drawing.Size(109, 83);
            this.lblClinica.TabIndex = 0;
            this.lblClinica.Tag = "SidebarTexto";
            this.lblClinica.Text = "CLÍNICA SANTANA PÉREZ";
            this.lblClinica.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // pnlPerfilUsuario
            // 
            this.pnlPerfilUsuario.BorderRadius = 14;
            this.pnlPerfilUsuario.Controls.Add(this.btnInicialesAvatar);
            this.pnlPerfilUsuario.Controls.Add(this.btnRolBadge);
            this.pnlPerfilUsuario.Controls.Add(this.lblNombreUsuario);
            this.pnlPerfilUsuario.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(244)))), ((int)(((byte)(249)))), ((int)(((byte)(255)))));
            this.pnlPerfilUsuario.Location = new System.Drawing.Point(31, 121);
            this.pnlPerfilUsuario.Name = "pnlPerfilUsuario";
            this.pnlPerfilUsuario.Size = new System.Drawing.Size(204, 146);
            this.pnlPerfilUsuario.TabIndex = 9;
            this.pnlPerfilUsuario.Tag = "IgnorarEstilo";
            // 
            // lblNombreUsuario
            // 
            this.lblNombreUsuario.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.lblNombreUsuario.Font = new System.Drawing.Font("Segoe UI", 7.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblNombreUsuario.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(45)))), ((int)(((byte)(55)))), ((int)(((byte)(70)))));
            this.lblNombreUsuario.Location = new System.Drawing.Point(24, 78);
            this.lblNombreUsuario.Name = "lblNombreUsuario";
            this.lblNombreUsuario.Size = new System.Drawing.Size(156, 23);
            this.lblNombreUsuario.TabIndex = 1;
            this.lblNombreUsuario.Text = "label1";
            this.lblNombreUsuario.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // btnRolBadge
            // 
            this.btnRolBadge.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.btnRolBadge.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(244)))), ((int)(((byte)(249)))), ((int)(((byte)(255)))));
            this.btnRolBadge.BorderRadius = 10;
            this.btnRolBadge.DisabledState.BorderColor = System.Drawing.Color.DarkGray;
            this.btnRolBadge.DisabledState.CustomBorderColor = System.Drawing.Color.DarkGray;
            this.btnRolBadge.DisabledState.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(169)))), ((int)(((byte)(169)))), ((int)(((byte)(169)))));
            this.btnRolBadge.DisabledState.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(141)))), ((int)(((byte)(141)))), ((int)(((byte)(141)))));
            this.btnRolBadge.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(38)))), ((int)(((byte)(88)))), ((int)(((byte)(166)))));
            this.btnRolBadge.Font = new System.Drawing.Font("Segoe UI", 7.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnRolBadge.ForeColor = System.Drawing.Color.White;
            this.btnRolBadge.Location = new System.Drawing.Point(35, 106);
            this.btnRolBadge.Name = "btnRolBadge";
            this.btnRolBadge.Size = new System.Drawing.Size(135, 24);
            this.btnRolBadge.TabIndex = 2;
            this.btnRolBadge.Tag = "IgnorarEstilo";
            this.btnRolBadge.Text = "Administrador";
            // 
            // btnInicialesAvatar
            // 
            this.btnInicialesAvatar.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.btnInicialesAvatar.DisabledState.BorderColor = System.Drawing.Color.DarkGray;
            this.btnInicialesAvatar.DisabledState.CustomBorderColor = System.Drawing.Color.DarkGray;
            this.btnInicialesAvatar.DisabledState.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(169)))), ((int)(((byte)(169)))), ((int)(((byte)(169)))));
            this.btnInicialesAvatar.DisabledState.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(141)))), ((int)(((byte)(141)))), ((int)(((byte)(141)))));
            this.btnInicialesAvatar.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(115)))), ((int)(((byte)(180)))), ((int)(((byte)(245)))));
            this.btnInicialesAvatar.Font = new System.Drawing.Font("Segoe UI", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnInicialesAvatar.ForeColor = System.Drawing.Color.White;
            this.btnInicialesAvatar.Location = new System.Drawing.Point(71, 11);
            this.btnInicialesAvatar.Name = "btnInicialesAvatar";
            this.btnInicialesAvatar.ShadowDecoration.Mode = Guna.UI2.WinForms.Enums.ShadowMode.Circle;
            this.btnInicialesAvatar.Size = new System.Drawing.Size(62, 62);
            this.btnInicialesAvatar.TabIndex = 3;
            this.btnInicialesAvatar.Tag = "IgnorarEstilo";
            this.btnInicialesAvatar.Text = "AS";
            // 
            // guna2Panel1
            // 
            this.guna2Panel1.BorderRadius = 14;
            this.guna2Panel1.Controls.Add(this.picLogoClinica);
            this.guna2Panel1.Controls.Add(this.lblClinica);
            this.guna2Panel1.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(235)))), ((int)(((byte)(247)))), ((int)(((byte)(254)))));
            this.guna2Panel1.Location = new System.Drawing.Point(31, 9);
            this.guna2Panel1.Name = "guna2Panel1";
            this.guna2Panel1.Size = new System.Drawing.Size(204, 112);
            this.guna2Panel1.TabIndex = 10;
            this.guna2Panel1.Tag = "IgnorarEstilo";
            // 
            // panelContenedor
            // 
            this.panelContenedor.Dock = System.Windows.Forms.DockStyle.Fill;
            this.panelContenedor.Location = new System.Drawing.Point(275, 0);
            this.panelContenedor.Name = "panelContenedor";
            this.panelContenedor.Size = new System.Drawing.Size(1649, 756);
            this.panelContenedor.TabIndex = 1;
            this.panelContenedor.Tag = "Fondo";
            // 
            // FrmPrincipal
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(120F, 120F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Dpi;
            this.ClientSize = new System.Drawing.Size(1924, 756);
            this.Controls.Add(this.panelContenedor);
            this.Controls.Add(this.panelMenu);
            this.Name = "FrmPrincipal";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Clínica Santana Pérez - Gestión de Citas Médicas";
            this.Load += new System.EventHandler(this.FrmPrincipal_Load);
            this.panelMenu.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.picLogoClinica)).EndInit();
            this.pnlPerfilUsuario.ResumeLayout(false);
            this.guna2Panel1.ResumeLayout(false);
            this.ResumeLayout(false);

        }

        #endregion

        private Guna.UI2.WinForms.Guna2Panel panelMenu;
        private System.Windows.Forms.Label lblClinica;
        private Guna.UI2.WinForms.Guna2GradientButton btnServicios;
        private Guna.UI2.WinForms.Guna2GradientButton btnReservas;
        private Guna.UI2.WinForms.Guna2GradientButton btnCerrarSesion;
        private Guna.UI2.WinForms.Guna2GradientButton btnUsuarios;
        private Guna.UI2.WinForms.Guna2GradientButton btnReportes;
        private System.Windows.Forms.Panel pnlDivisorMenu;
        private System.Windows.Forms.Panel pnlDivisorBotones;
        private System.Windows.Forms.PictureBox picLogoClinica;
        private Guna.UI2.WinForms.Guna2Panel pnlPerfilUsuario;
        private Guna.UI2.WinForms.Guna2Button btnRolBadge;
        private System.Windows.Forms.Label lblNombreUsuario;
        private Guna.UI2.WinForms.Guna2CircleButton btnInicialesAvatar;
        private Guna.UI2.WinForms.Guna2Panel guna2Panel1;
        private Guna.UI2.WinForms.Guna2Panel panelContenedor;
    }
}
using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;
using Guna.UI2.WinForms;

namespace Prog2.SistemaReservaCitasMedicas.UI
{
    public static class EstilosUI
    {
        public static readonly Color AzulCobalto =
            Color.FromArgb(38, 88, 166);

        public static readonly Color AzulCeleste =
            Color.FromArgb(98, 168, 220);

        public static readonly Color FondoPrincipal =
            Color.FromArgb(235, 247, 254);

        public static readonly Color TextoOscuro =
            Color.FromArgb(45, 55, 70);

        public static readonly Color TextoSuave =
            Color.FromArgb(120, 130, 145);

        public static readonly Color BordeSuave =
            Color.FromArgb(215, 222, 230);
        public static readonly Color AzulCielo =
            Color.FromArgb(0, 168, 232);
        public static readonly Color AzulDegradadoInicio =
            Color.FromArgb(56, 152, 236);

        public static void AplicarEstilo(Form formulario)
        {
            formulario.BackColor = FondoPrincipal;
            AplicarEnControles(formulario.Controls);
        }

        private static void AplicarEnControles(
            Control.ControlCollection controles)
        {
            foreach (Control ctrl in controles)
            {
                string tag = ctrl.Tag?.ToString() ?? string.Empty;

                if (ctrl is Label lbl)
                {
                    EstilizarEtiqueta(lbl, tag);
                }
                else if (ctrl is Guna2Panel panel &&
                         tag.Equals("Card",
                             StringComparison.OrdinalIgnoreCase))
                {
                    panel.FillColor = Color.White;
                    panel.BorderRadius = 16;
                    panel.BorderThickness = 1;
                    panel.BorderColor =
                        Color.FromArgb(225, 232, 240);
                }
                else if (ctrl is Guna2ComboBox cmb)
                {
                    EstilizarComboBox(cmb);
                }
                else if (ctrl is Guna2DateTimePicker dtp)
                {
                    EstilizarDateTimePicker(dtp);
                }
                else if (ctrl is Guna2GradientButton btnGrad)
                {
                    EstilizarBotonGradiente(btnGrad);
                }
                else if (ctrl is Guna2Button btn)
                {
                    EstilizarBoton(btn, tag);
                }
                else if (ctrl is Guna2TextBox txt)
                {
                    EstilizarTextBox(txt);
                }
                else if (ctrl is Guna2DataGridView dgv)
                {
                    EstilizarTabla(dgv);
                }

                if (ctrl.HasChildren)
                {
                    AplicarEnControles(ctrl.Controls);
                }
            }
        }

        private static void EstilizarEtiqueta(Label lbl, string tag)
        {
            if (tag.Equals("IgnorarEstilo",
                StringComparison.OrdinalIgnoreCase))
            {
                return;
            }

            lbl.BackColor = ObtenerColorFondoReal(lbl);

            if (tag.Equals("Titulo",
                StringComparison.OrdinalIgnoreCase))
            {
                lbl.ForeColor = AzulCobalto;
            }
            else if (tag.Equals("Subtitulo",
                StringComparison.OrdinalIgnoreCase))
            {
                lbl.ForeColor = TextoSuave;
            }
        }

        private static Color ObtenerColorFondoReal(Control control)
        {
            Control actual = control.Parent;

            while (actual != null)
            {
                if (actual is Guna2Panel gunaPanel &&
                    gunaPanel.FillColor != Color.Transparent &&
                    gunaPanel.FillColor.A == 255)
                {
                    return gunaPanel.FillColor;
                }

                if (actual is Guna2GradientPanel gradPanel &&
                    gradPanel.FillColor != Color.Transparent &&
                    gradPanel.FillColor.A == 255)
                {
                    return gradPanel.FillColor;
                }

                if (!(actual is Guna2Panel) &&
                    !(actual is Guna2GradientPanel) &&
                    !(actual is FlowLayoutPanel) &&
                    actual.BackColor != Color.Transparent &&
                    actual.BackColor.A == 255)
                {
                    return actual.BackColor;
                }

                actual = actual.Parent;
            }

            return FondoPrincipal;
        }

        private static void EstilizarBotonGradiente(
            Guna2GradientButton btn)
        {
            btn.BackColor = ObtenerColorFondoReal(btn);
            btn.AutoSize = false;
            btn.Padding = new Padding(0);
            btn.BorderRadius = btn.Height / 2;
            btn.FillColor = AzulDegradadoInicio;
            btn.FillColor2 = AzulCobalto;
            btn.ForeColor = Color.White;
        }

        private static void EstilizarBoton(
            Guna2Button btn, string tag)
        {
            btn.BackColor = ObtenerColorFondoReal(btn);

            if (tag.Equals("IgnorarEstilo",
                StringComparison.OrdinalIgnoreCase))
            {
                return;
            }

            btn.AutoSize = false;
            btn.Padding = new Padding(0);
            btn.BorderRadius = btn.Height / 2;

            if (tag.Equals("Secundario",
                StringComparison.OrdinalIgnoreCase))
            {
                btn.FillColor = Color.FromArgb(238, 242, 247);
                btn.ForeColor = TextoOscuro;
                btn.HoverState.FillColor =
                    Color.FromArgb(224, 230, 238);
            }
        }

        private static void EstilizarTextBox(Guna2TextBox txt)
        {
            txt.BackColor = ObtenerColorFondoReal(txt);
            txt.BorderRadius = txt.Height / 2;
            txt.FillColor = Color.White;
            txt.ForeColor = TextoOscuro;
            txt.BorderColor = BordeSuave;
            txt.FocusedState.BorderColor = AzulCobalto;
            txt.HoverState.BorderColor = AzulCeleste;
        }

        private static void EstilizarComboBox(Guna2ComboBox cmb)
        {
            cmb.BackColor = ObtenerColorFondoReal(cmb);
            cmb.BorderRadius = cmb.Height / 2;
            cmb.FillColor = Color.White;
            cmb.ForeColor = TextoOscuro;
            cmb.BorderColor = BordeSuave;
            cmb.FocusedState.BorderColor = AzulCobalto;
        }

        private static void EstilizarDateTimePicker(
            Guna2DateTimePicker dtp)
        {
            dtp.BackColor = ObtenerColorFondoReal(dtp);
            dtp.BorderRadius = dtp.Height / 2;
            dtp.FillColor = Color.White;
            dtp.ForeColor = TextoOscuro;
            dtp.BorderColor = BordeSuave;
            dtp.BorderThickness = 1;
        }

        private static void EstilizarTabla(Guna2DataGridView dgv)
        {
            dgv.EnableHeadersVisualStyles = false;
            dgv.ColumnHeadersVisible = true;
            dgv.ColumnHeadersHeightSizeMode =
                DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            dgv.ColumnHeadersHeight = 36;

            dgv.BackgroundColor = Color.White;
            dgv.GridColor = Color.FromArgb(235, 240, 246);

            dgv.ThemeStyle.HeaderStyle.Height = 36;
            dgv.ThemeStyle.HeaderStyle.BackColor = AzulCobalto;
            dgv.ThemeStyle.HeaderStyle.ForeColor = Color.White;
            dgv.ThemeStyle.HeaderStyle.Font =
                new Font("Segoe UI", 9.5f, FontStyle.Bold);

            dgv.ColumnHeadersDefaultCellStyle.BackColor = AzulCobalto;
            dgv.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
            dgv.ColumnHeadersDefaultCellStyle.Font =
                new Font("Segoe UI", 9.5f, FontStyle.Bold);

            dgv.DefaultCellStyle.BackColor = Color.White;
            dgv.DefaultCellStyle.ForeColor = TextoOscuro;
            dgv.DefaultCellStyle.SelectionBackColor =
                Color.FromArgb(228, 241, 253);
            dgv.DefaultCellStyle.SelectionForeColor = AzulCobalto;
            dgv.AlternatingRowsDefaultCellStyle.BackColor =
                Color.FromArgb(248, 251, 255);
        }

        public static void ConfigurarEncabezadoModulo(
            PictureBox picIcono,
            Label lblTitulo,
            Label lblSubtitulo,
            string tipoIcono)
        {
            if (picIcono != null)
            {
                picIcono.BackColor = Color.Transparent;
                picIcono.SizeMode = PictureBoxSizeMode.Zoom;
                picIcono.Size = new Size(28, 28);
                picIcono.Location = new Point(22, 16);
                picIcono.Image?.Dispose();
                picIcono.Image =
                    CrearIconoMenu(tipoIcono, AzulCobalto);
            }

            if (lblTitulo != null)
            {
                lblTitulo.Tag = "IgnorarEstilo";
                lblTitulo.AutoSize = true;
                lblTitulo.Font =
                    new Font("Segoe UI", 16f, FontStyle.Bold);
                lblTitulo.ForeColor = AzulCobalto;
                lblTitulo.Location = new Point(56, 14);
            }

            if (lblSubtitulo != null)
            {
                lblSubtitulo.Tag = "IgnorarEstilo";
                lblSubtitulo.AutoSize = true;
                lblSubtitulo.Font =
                    new Font("Segoe UI", 9.5f, FontStyle.Regular);
                lblSubtitulo.ForeColor = TextoSuave;
                lblSubtitulo.Location = new Point(58, 44);
            }
        }

        public static Bitmap CrearIconoMenu(
            string tipo, Color color)
        {
            Bitmap bmp = new Bitmap(48, 48);
            using (Graphics g = Graphics.FromImage(bmp))
            {
                g.SmoothingMode = SmoothingMode.AntiAlias;
                g.Clear(Color.Transparent);

                using (Pen lapiz = new Pen(color, 3.6f))
                {
                    lapiz.StartCap = LineCap.Round;
                    lapiz.EndCap = LineCap.Round;
                    lapiz.LineJoin = LineJoin.Round;

                    switch (tipo)
                    {
                        case "citas":
                            g.DrawRectangle(lapiz, 8, 12, 32, 28);
                            g.DrawLine(lapiz, 8, 21, 40, 21);
                            g.DrawLine(lapiz, 16, 7, 16, 15);
                            g.DrawLine(lapiz, 32, 7, 32, 15);
                            g.DrawLine(lapiz, 17, 30, 22, 35);
                            g.DrawLine(lapiz, 22, 35, 32, 26);
                            break;

                        case "servicios":
                            g.DrawLine(lapiz, 24, 9, 24, 39);
                            g.DrawLine(lapiz, 9, 24, 39, 24);
                            break;

                        case "usuarios":
                            g.DrawEllipse(lapiz, 16, 8, 16, 16);
                            g.DrawArc(lapiz, 8, 26, 32, 24, 180, 180);
                            break;

                        case "reportes":
                            g.DrawLine(lapiz, 11, 38, 11, 26);
                            g.DrawLine(lapiz, 24, 38, 24, 14);
                            g.DrawLine(lapiz, 37, 38, 37, 20);
                            g.DrawLine(lapiz, 7, 38, 41, 38);
                            break;

                        case "salir":
                            g.DrawLine(lapiz, 22, 9, 10, 9);
                            g.DrawLine(lapiz, 10, 9, 10, 39);
                            g.DrawLine(lapiz, 10, 39, 22, 39);
                            g.DrawLine(lapiz, 19, 24, 39, 24);
                            g.DrawLine(lapiz, 31, 16, 39, 24);
                            g.DrawLine(lapiz, 31, 32, 39, 24);
                            break;
                    }
                }
            }
            return bmp;
        }
    }
}
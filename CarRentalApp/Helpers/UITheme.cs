using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;

namespace CarRentalManagementSystem.Helpers
{
    public static class UITheme
    {
        // Color Palette
        public static Color DarkBlue = Color.FromArgb(10, 25, 60);
        public static Color MidBlue = Color.FromArgb(13, 43, 100);
        public static Color AccentBlue = Color.FromArgb(30, 80, 180);
        public static Color Yellow = Color.FromArgb(255, 193, 7);
        public static Color DarkYellow = Color.FromArgb(230, 165, 0);
        public static Color White = Color.White;
        public static Color LightGray = Color.FromArgb(240, 244, 255);
        public static Color DarkText = Color.FromArgb(20, 30, 60);
        public static Color SubText = Color.FromArgb(100, 120, 160);
        public static Color ErrorRed = Color.FromArgb(220, 53, 69);
        public static Color SuccessGreen = Color.FromArgb(40, 167, 69);
        public static Color CardBg = Color.FromArgb(15, 35, 80);
        public static Color InputBg = Color.FromArgb(20, 50, 110);
        public static Color PanelBg = Color.FromArgb(8, 18, 45);

        public static Font TitleFont = new Font("Segoe UI", 28, FontStyle.Bold);
        public static Font SubTitleFont = new Font("Segoe UI", 16, FontStyle.Bold);
        public static Font NormalFont = new Font("Segoe UI", 10, FontStyle.Regular);
        public static Font BoldFont = new Font("Segoe UI", 10, FontStyle.Bold);
        public static Font SmallFont = new Font("Segoe UI", 8, FontStyle.Regular);
        public static Font LargeFont = new Font("Segoe UI", 12, FontStyle.Regular);
        public static Font ButtonFont = new Font("Segoe UI", 10, FontStyle.Bold);
        public static Font CardTitleFont = new Font("Segoe UI", 13, FontStyle.Bold);

        public static Button CreatePrimaryButton(string text, int width = 200, int height = 45)
        {
            var btn = new Button
            {
                Text = text,
                Width = width,
                Height = height,
                FlatStyle = FlatStyle.Flat,
                BackColor = Yellow,
                ForeColor = DarkBlue,
                Font = ButtonFont,
                Cursor = Cursors.Hand
            };
            btn.FlatAppearance.BorderSize = 0;
            btn.FlatAppearance.MouseOverBackColor = DarkYellow;
            AddRoundedCorners(btn, 8);
            return btn;
        }

        public static Button CreateSecondaryButton(string text, int width = 200, int height = 45)
        {
            var btn = new Button
            {
                Text = text,
                Width = width,
                Height = height,
                FlatStyle = FlatStyle.Flat,
                BackColor = Color.Transparent,
                ForeColor = Yellow,
                Font = ButtonFont,
                Cursor = Cursors.Hand
            };
            btn.FlatAppearance.BorderSize = 1;
            btn.FlatAppearance.BorderColor = Yellow;
            btn.FlatAppearance.MouseOverBackColor = Color.FromArgb(40, 255, 193, 7);
            return btn;
        }

        public static Button CreateDangerButton(string text, int width = 200, int height = 40)
        {
            var btn = new Button
            {
                Text = text,
                Width = width,
                Height = height,
                FlatStyle = FlatStyle.Flat,
                BackColor = ErrorRed,
                ForeColor = White,
                Font = ButtonFont,
                Cursor = Cursors.Hand
            };
            btn.FlatAppearance.BorderSize = 0;
            btn.FlatAppearance.MouseOverBackColor = Color.FromArgb(185, 40, 55);
            AddRoundedCorners(btn, 6);
            return btn;
        }

        public static Button CreateSuccessButton(string text, int width = 200, int height = 40)
        {
            var btn = new Button
            {
                Text = text,
                Width = width,
                Height = height,
                FlatStyle = FlatStyle.Flat,
                BackColor = SuccessGreen,
                ForeColor = White,
                Font = ButtonFont,
                Cursor = Cursors.Hand
            };
            btn.FlatAppearance.BorderSize = 0;
            btn.FlatAppearance.MouseOverBackColor = Color.FromArgb(30, 130, 55);
            AddRoundedCorners(btn, 6);
            return btn;
        }

        public static TextBox CreateStyledTextBox(string placeholder = "", int width = 300, int height = 40)
        {
            var tb = new TextBox
            {
                Width = width,
                Height = height,
                BackColor = InputBg,
                ForeColor = White,
                Font = NormalFont,
                BorderStyle = BorderStyle.FixedSingle,
                Padding = new Padding(5)
            };
            return tb;
        }

        public static Label CreateLabel(string text, Color? color = null, Font? font = null)
        {
            return new Label
            {
                Text = text,
                ForeColor = color ?? White,
                Font = font ?? NormalFont,
                AutoSize = true,
                BackColor = Color.Transparent
            };
        }

        public static Panel CreateCard(int width, int height, Color? backColor = null)
        {
            var panel = new Panel
            {
                Width = width,
                Height = height,
                BackColor = backColor ?? CardBg
            };
            AddRoundedCornersToPanel(panel, 12);
            return panel;
        }

        public static void AddRoundedCorners(Control control, int radius)
        {
            control.Paint += (s, e) =>
            {
                var path = GetRoundedPath(new Rectangle(0, 0, control.Width, control.Height), radius);
                control.Region = new Region(path);
            };
        }

        public static void AddRoundedCornersToPanel(Panel panel, int radius)
        {
            panel.Paint += (s, e) =>
            {
                var path = GetRoundedPath(new Rectangle(0, 0, panel.Width, panel.Height), radius);
                panel.Region = new Region(path);
            };
        }

        public static GraphicsPath GetRoundedPath(Rectangle rect, int radius)
        {
            var path = new GraphicsPath();
            path.AddArc(rect.X, rect.Y, radius * 2, radius * 2, 180, 90);
            path.AddArc(rect.Right - radius * 2, rect.Y, radius * 2, radius * 2, 270, 90);
            path.AddArc(rect.Right - radius * 2, rect.Bottom - radius * 2, radius * 2, radius * 2, 0, 90);
            path.AddArc(rect.X, rect.Bottom - radius * 2, radius * 2, radius * 2, 90, 90);
            path.CloseFigure();
            return path;
        }

        public static void DrawGradientBackground(PaintEventArgs e, Control control, Color color1, Color color2, float angle = 45f)
        {
            using var brush = new LinearGradientBrush(
                new Rectangle(0, 0, control.Width, control.Height),
                color1, color2, angle);
            e.Graphics.FillRectangle(brush, new Rectangle(0, 0, control.Width, control.Height));
        }

        public static void SetupDataGridView(DataGridView dgv)
        {
            dgv.BackgroundColor = PanelBg;
            dgv.GridColor = Color.FromArgb(30, 60, 120);
            dgv.BorderStyle = BorderStyle.None;
            dgv.ColumnHeadersDefaultCellStyle = new DataGridViewCellStyle
            {
                BackColor = MidBlue,
                ForeColor = Yellow,
                Font = BoldFont,
                Alignment = DataGridViewContentAlignment.MiddleCenter
            };
            dgv.DefaultCellStyle = new DataGridViewCellStyle
            {
                BackColor = CardBg,
                ForeColor = White,
                Font = NormalFont,
                SelectionBackColor = AccentBlue,
                SelectionForeColor = White
            };
            dgv.AlternatingRowsDefaultCellStyle = new DataGridViewCellStyle
            {
                BackColor = Color.FromArgb(12, 28, 65),
                ForeColor = White,
                SelectionBackColor = AccentBlue,
                SelectionForeColor = White
            };
            dgv.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgv.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgv.RowHeadersVisible = false;
            dgv.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgv.ReadOnly = true;
            dgv.AllowUserToAddRows = false;
            dgv.AllowUserToDeleteRows = false;
        }
    }
}

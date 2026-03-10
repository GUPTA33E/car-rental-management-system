using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;
using CarRentalManagementSystem.Helpers;
using CarRentalManagementSystem.Models;

namespace CarRentalManagementSystem.Forms
{
    public class AdminLoginForm : Form
    {
        private TextBox txtUsername = null!;
        private TextBox txtPassword = null!;
        private Label lblError = null!;

        public AdminLoginForm()
        {
            InitializeComponent();
            BuildUI();
        }

        private void InitializeComponent()
        {
            this.Text = "Admin Login - Car Rental System";
            this.Size = new Size(440, 520);
            this.StartPosition = FormStartPosition.CenterParent;
            this.BackColor = UITheme.DarkBlue;
            this.FormBorderStyle = FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
        }

        private void BuildUI()
        {
            this.Paint += (s, e) =>
            {
                UITheme.DrawGradientBackground(e, this, Color.FromArgb(5, 10, 35), Color.FromArgb(20, 40, 90), 120f);
            };

            var card = new Panel
            {
                Width = 380,
                Height = 440,
                BackColor = UITheme.CardBg,
                Location = new Point(30, 35)
            };
            UITheme.AddRoundedCornersToPanel(card, 16);
            card.Paint += (s, e) =>
            {
                UITheme.DrawGradientBackground(e, card, UITheme.CardBg, UITheme.MidBlue, 160f);
                using var pen = new Pen(Color.FromArgb(200, 50, 50), 3);
                e.Graphics.DrawLine(pen, 0, 0, card.Width, 0);
            };

            var iconLbl = new Label { Text = "🔧", Font = new Font("Segoe UI Emoji", 36), AutoSize = true, BackColor = Color.Transparent, Location = new Point(155, 20) };
            var titleLbl = UITheme.CreateLabel("Admin Panel", UITheme.White, new Font("Segoe UI", 22, FontStyle.Bold));
            titleLbl.Location = new Point(100, 90);
            var subLbl = UITheme.CreateLabel("Car Rental Management", UITheme.SubText, new Font("Segoe UI", 9));
            subLbl.Location = new Point(110, 125);

            var badgeLbl = new Label
            {
                Text = "🔴 RESTRICTED ACCESS",
                Font = new Font("Segoe UI", 8, FontStyle.Bold),
                BackColor = Color.FromArgb(80, 220, 53, 69),
                ForeColor = UITheme.ErrorRed,
                AutoSize = true,
                Padding = new Padding(8, 3, 8, 3),
                Location = new Point(100, 148)
            };

            // Username
            var lblU = UITheme.CreateLabel("👤 Username", UITheme.SubText, new Font("Segoe UI", 9, FontStyle.Bold));
            lblU.Location = new Point(30, 178);
            txtUsername = new TextBox
            {
                Location = new Point(30, 198),
                Width = 320,
                Height = 42,
                BackColor = UITheme.InputBg,
                ForeColor = UITheme.White,
                Font = new Font("Segoe UI", 11),
                BorderStyle = BorderStyle.FixedSingle,
                Text = "admin"
            };

            // Password
            var lblP = UITheme.CreateLabel("🔒 Password", UITheme.SubText, new Font("Segoe UI", 9, FontStyle.Bold));
            lblP.Location = new Point(30, 252);
            txtPassword = new TextBox
            {
                Location = new Point(30, 272),
                Width = 320,
                Height = 42,
                BackColor = UITheme.InputBg,
                ForeColor = UITheme.White,
                Font = new Font("Segoe UI", 11),
                BorderStyle = BorderStyle.FixedSingle,
                PasswordChar = '●'
            };

            lblError = new Label
            {
                Text = "",
                Font = new Font("Segoe UI", 9, FontStyle.Bold),
                ForeColor = UITheme.ErrorRed,
                AutoSize = false,
                Width = 320,
                Height = 25,
                Location = new Point(30, 325),
                BackColor = Color.Transparent,
                TextAlign = ContentAlignment.MiddleCenter
            };

            var btnLogin = new Button
            {
                Text = "🔧 Admin Login",
                Location = new Point(30, 355),
                Width = 320,
                Height = 48,
                FlatStyle = FlatStyle.Flat,
                BackColor = Color.FromArgb(200, 50, 50),
                ForeColor = UITheme.White,
                Font = new Font("Segoe UI", 12, FontStyle.Bold),
                Cursor = Cursors.Hand
            };
            btnLogin.FlatAppearance.BorderSize = 0;
            btnLogin.FlatAppearance.MouseOverBackColor = Color.FromArgb(160, 30, 30);
            UITheme.AddRoundedCorners(btnLogin, 8);
            btnLogin.Click += BtnLogin_Click;

            var hintLbl = UITheme.CreateLabel("Default: admin / admin123", Color.FromArgb(80, 100, 140), new Font("Segoe UI", 8));
            hintLbl.Location = new Point(115, 413);

            card.Controls.AddRange(new Control[] {
                iconLbl, titleLbl, subLbl, badgeLbl,
                lblU, txtUsername, lblP, txtPassword,
                lblError, btnLogin, hintLbl
            });
            this.Controls.Add(card);

            this.KeyPreview = true;
            this.KeyDown += (s, e) => { if (e.KeyCode == Keys.Enter) BtnLogin_Click(s, e); };
        }

        private void BtnLogin_Click(object? sender, EventArgs e)
        {
            string username = txtUsername.Text.Trim();
            string password = txtPassword.Text.Trim();

            if (string.IsNullOrEmpty(username) || string.IsNullOrEmpty(password))
            {
                lblError.Text = "⚠️ Please enter credentials!";
                return;
            }

            // Check admin credentials
            bool valid = (username == "admin" || username == "admin@carrental.com") && password == "admin123";
            if (!valid)
            {
                valid = DataHelper.AuthenticateAdmin(username, password) != null;
            }

            if (valid)
            {
                lblError.ForeColor = UITheme.SuccessGreen;
                lblError.Text = "✅ Access granted!";
                var t = new System.Windows.Forms.Timer { Interval = 600 };
                t.Tick += (ts, te) =>
                {
                    t.Stop();
                    this.Close();
                    new AdminDashboard().Show();
                };
                t.Start();
            }
            else
            {
                lblError.ForeColor = UITheme.ErrorRed;
                lblError.Text = "❌ Invalid admin credentials!";
                txtPassword.Clear();
            }
        }
    }
}

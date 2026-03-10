using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Text.RegularExpressions;
using System.Windows.Forms;
using CarRentalManagementSystem.Helpers;
using CarRentalManagementSystem.Models;

namespace CarRentalManagementSystem.Forms
{
    public class SignupForm : Form
    {
        private TextBox txtName = null!, txtEmail = null!, txtPhone = null!;
        private TextBox txtPassword = null!, txtConfirmPassword = null!, txtLicense = null!;
        private Label lblError = null!;

        public SignupForm()
        {
            InitializeComponent();
            BuildUI();
        }

        private void InitializeComponent()
        {
            this.Text = "Sign Up - Car Rental";
            this.Size = new Size(520, 720);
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
                UITheme.DrawGradientBackground(e, this, UITheme.MidBlue, UITheme.PanelBg, 120f);
                e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;
                using var brush = new SolidBrush(Color.FromArgb(15, UITheme.Yellow));
                e.Graphics.FillEllipse(brush, this.Width - 120, -60, 200, 200);
            };

            // Scroll container
            var scroll = new Panel
            {
                Dock = DockStyle.Fill,
                AutoScroll = true,
                BackColor = Color.Transparent
            };

            var card = new Panel
            {
                Width = 440,
                Height = 640,
                BackColor = UITheme.CardBg,
                Location = new Point(38, 30)
            };
            UITheme.AddRoundedCornersToPanel(card, 16);
            card.Paint += (s, e) =>
            {
                UITheme.DrawGradientBackground(e, card, UITheme.CardBg, UITheme.MidBlue, 160f);
                using var pen = new Pen(UITheme.Yellow, 3);
                e.Graphics.DrawLine(pen, 0, 0, card.Width, 0);
            };

            // Header
            var iconLabel = new Label { Text = "📝", Font = new Font("Segoe UI Emoji", 32), AutoSize = true, BackColor = Color.Transparent, Location = new Point(185, 20) };
            var titleLabel = UITheme.CreateLabel("Create Account", UITheme.White, new Font("Segoe UI", 20, FontStyle.Bold));
            titleLabel.Location = new Point(120, 85);
            var subtitleLabel = UITheme.CreateLabel("Join CarRent India Today!", UITheme.SubText, new Font("Segoe UI", 9));
            subtitleLabel.Location = new Point(145, 115);

            // Fields
            int y = 150;
            txtName = CreateField(card, "👤 Full Name", "Enter your full name", y); y += 70;
            txtEmail = CreateField(card, "📧 Email Address", "Enter your email", y); y += 70;
            txtPhone = CreateField(card, "📱 Phone Number", "Enter 10-digit phone", y); y += 70;
            txtLicense = CreateField(card, "🪪 Driving License No.", "e.g. MH2019...", y); y += 70;
            txtPassword = CreateField(card, "🔒 Password", "", y, true); y += 70;
            txtConfirmPassword = CreateField(card, "🔒 Confirm Password", "", y, true); y += 70;

            lblError = new Label
            {
                Text = "",
                Font = new Font("Segoe UI", 9, FontStyle.Bold),
                ForeColor = UITheme.ErrorRed,
                AutoSize = false,
                Width = 380,
                Height = 25,
                Location = new Point(30, y),
                BackColor = Color.Transparent,
                TextAlign = ContentAlignment.MiddleCenter
            };
            y += 30;

            var btnRegister = UITheme.CreatePrimaryButton("📝 Create Account", 380, 48);
            btnRegister.Location = new Point(30, y);
            btnRegister.Font = new Font("Segoe UI", 12, FontStyle.Bold);
            btnRegister.Click += BtnRegister_Click;
            y += 60;

            // Already have account
            var loginPanel = new FlowLayoutPanel { Location = new Point(95, y), AutoSize = true, BackColor = Color.Transparent };
            loginPanel.Controls.Add(new Label { Text = "Already have an account?", Font = new Font("Segoe UI", 9), ForeColor = UITheme.SubText, AutoSize = true, BackColor = Color.Transparent });
            var lnkLogin = new LinkLabel { Text = "Login", Font = new Font("Segoe UI", 9, FontStyle.Bold), LinkColor = UITheme.Yellow, AutoSize = true, BackColor = Color.Transparent };
            lnkLogin.Click += (s, e) => { this.Close(); new LoginForm().ShowDialog(); };
            loginPanel.Controls.Add(lnkLogin);

            card.Controls.AddRange(new Control[] { iconLabel, titleLabel, subtitleLabel, lblError, btnRegister, loginPanel });
            card.Height = y + 80;

            scroll.Controls.Add(card);
            this.Controls.Add(scroll);

            this.KeyPreview = true;
            this.KeyDown += (s, e) => { if (e.KeyCode == Keys.Enter) BtnRegister_Click(s, e); };
        }

        private TextBox CreateField(Panel parent, string labelText, string placeholder, int y, bool isPassword = false)
        {
            var lbl = UITheme.CreateLabel(labelText, UITheme.SubText, new Font("Segoe UI", 9, FontStyle.Bold));
            lbl.Location = new Point(30, y);
            parent.Controls.Add(lbl);

            var txt = new TextBox
            {
                Location = new Point(30, y + 20),
                Width = 380,
                Height = 40,
                BackColor = UITheme.InputBg,
                ForeColor = UITheme.White,
                Font = new Font("Segoe UI", 11),
                BorderStyle = BorderStyle.FixedSingle
            };
            if (isPassword)
            {
                txt.PasswordChar = '●';
            }
            else if (!string.IsNullOrEmpty(placeholder))
            {
                txt.Text = placeholder;
                txt.ForeColor = UITheme.SubText;
                txt.GotFocus += (s, e) =>
                {
                    if (txt.Text == placeholder) { txt.Text = ""; txt.ForeColor = UITheme.White; }
                };
                txt.LostFocus += (s, e) =>
                {
                    if (txt.Text == "") { txt.Text = placeholder; txt.ForeColor = UITheme.SubText; }
                };
            }
            parent.Controls.Add(txt);
            return txt;
        }

        private void BtnRegister_Click(object? sender, EventArgs e)
        {
            string name = GetValue(txtName, "Enter your full name");
            string email = GetValue(txtEmail, "Enter your email");
            string phone = GetValue(txtPhone, "Enter 10-digit phone");
            string license = GetValue(txtLicense, "e.g. MH2019...");
            string password = txtPassword.Text.Trim();
            string confirmPassword = txtConfirmPassword.Text.Trim();

            // Validations
            if (string.IsNullOrEmpty(name) || string.IsNullOrEmpty(email) ||
                string.IsNullOrEmpty(phone) || string.IsNullOrEmpty(license) ||
                string.IsNullOrEmpty(password) || string.IsNullOrEmpty(confirmPassword))
            {
                ShowError("⚠️ Please fill in all fields!");
                return;
            }

            if (!Regex.IsMatch(email, @"^[^@\s]+@[^@\s]+\.[^@\s]+$"))
            {
                ShowError("⚠️ Invalid email format!");
                return;
            }

            if (!Regex.IsMatch(phone, @"^\d{10}$"))
            {
                ShowError("⚠️ Phone must be 10 digits!");
                return;
            }

            if (password.Length < 6)
            {
                ShowError("⚠️ Password must be at least 6 characters!");
                return;
            }

            if (password != confirmPassword)
            {
                ShowError("⚠️ Passwords do not match!");
                return;
            }

            // Check if email already exists
            var existing = DataHelper.Data.Users.Find(u =>
                u.Email.Equals(email, StringComparison.OrdinalIgnoreCase));
            if (existing != null)
            {
                ShowError("⚠️ Email already registered!");
                return;
            }

            // Create user
            var newUser = new User
            {
                Id = DataHelper.GetNextUserId(),
                FullName = name,
                Email = email,
                Phone = phone,
                Password = password,
                DrivingLicense = license,
                RegisteredOn = DateTime.Now,
                IsAdmin = false
            };
            DataHelper.Data.Users.Add(newUser);
            DataHelper.Save();

            lblError.ForeColor = UITheme.SuccessGreen;
            lblError.Text = "✅ Account created successfully!";

            var t = new System.Windows.Forms.Timer { Interval = 1200 };
            t.Tick += (ts, te) =>
            {
                t.Stop();
                AppState.CurrentUser = newUser;
                this.Close();
                new ClientDashboard().Show();
            };
            t.Start();
        }

        private string GetValue(TextBox tb, string placeholder)
        {
            string val = tb.Text.Trim();
            return val == placeholder ? "" : val;
        }

        private void ShowError(string msg)
        {
            lblError.ForeColor = UITheme.ErrorRed;
            lblError.Text = msg;
        }
    }
}

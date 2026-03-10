using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;
using CarRentalManagementSystem.Helpers;
using CarRentalManagementSystem.Models;

namespace CarRentalManagementSystem.Forms
{
    public class LoginForm : Form
    {
        private TextBox txtEmail = null!;
        private TextBox txtPassword = null!;
        private Label lblError = null!;
        private CheckBox chkShowPassword = null!;

        public LoginForm()
        {
            InitializeComponent();
            BuildUI();
        }

        private void InitializeComponent()
        {
            this.Text = "Client Login - Car Rental";
            this.Size = new Size(480, 620);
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
                UITheme.DrawGradientBackground(e, this, UITheme.PanelBg, UITheme.MidBlue, 135f);
                // Decorative circle
                e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;
                using var brush = new SolidBrush(Color.FromArgb(15, UITheme.Yellow));
                e.Graphics.FillEllipse(brush, this.Width - 150, -80, 250, 250);
                e.Graphics.FillEllipse(brush, -80, this.Height - 150, 200, 200);
            };

            // Card panel
            var card = new Panel
            {
                Width = 400,
                Height = 520,
                BackColor = UITheme.CardBg,
                Location = new Point(40, 50)
            };
            UITheme.AddRoundedCornersToPanel(card, 16);
            card.Paint += (s, e) =>
            {
                UITheme.DrawGradientBackground(e, card, UITheme.CardBg, UITheme.MidBlue, 160f);
                // Top accent line
                using var pen = new Pen(UITheme.Yellow, 3);
                e.Graphics.DrawLine(pen, 0, 0, card.Width, 0);
            };

            // Icon
            var iconLabel = new Label
            {
                Text = "🔑",
                Font = new Font("Segoe UI Emoji", 36),
                AutoSize = true,
                BackColor = Color.Transparent,
                Location = new Point(167, 25)
            };

            // Title
            var titleLabel = new Label
            {
                Text = "Welcome Back!",
                Font = new Font("Segoe UI", 20, FontStyle.Bold),
                ForeColor = UITheme.White,
                AutoSize = true,
                BackColor = Color.Transparent,
                Location = new Point(105, 100)
            };

            // Subtitle
            var subtitleLabel = new Label
            {
                Text = "Login to your CarRent account",
                Font = new Font("Segoe UI", 9),
                ForeColor = UITheme.SubText,
                AutoSize = true,
                BackColor = Color.Transparent,
                Location = new Point(105, 130)
            };

            // Email
            var lblEmail = UITheme.CreateLabel("📧 Email / Username", UITheme.SubText, new Font("Segoe UI", 9, FontStyle.Bold));
            lblEmail.Location = new Point(30, 165);

            txtEmail = new TextBox
            {
                Location = new Point(30, 185),
                Width = 340,
                Height = 45,
                BackColor = UITheme.InputBg,
                ForeColor = UITheme.White,
                Font = new Font("Segoe UI", 11),
                BorderStyle = BorderStyle.FixedSingle,
                Text = "Enter your email"
            };
            txtEmail.GotFocus += (s, e) => { if (txtEmail.Text == "Enter your email") txtEmail.Text = ""; };
            txtEmail.LostFocus += (s, e) => { if (txtEmail.Text == "") txtEmail.Text = "Enter your email"; };

            // Password
            var lblPass = UITheme.CreateLabel("🔒 Password", UITheme.SubText, new Font("Segoe UI", 9, FontStyle.Bold));
            lblPass.Location = new Point(30, 240);

            txtPassword = new TextBox
            {
                Location = new Point(30, 260),
                Width = 340,
                Height = 45,
                BackColor = UITheme.InputBg,
                ForeColor = UITheme.White,
                Font = new Font("Segoe UI", 11),
                BorderStyle = BorderStyle.FixedSingle,
                PasswordChar = '●'
            };

            // Show password
            chkShowPassword = new CheckBox
            {
                Text = "Show Password",
                Location = new Point(30, 315),
                AutoSize = true,
                ForeColor = UITheme.SubText,
                Font = new Font("Segoe UI", 9),
                BackColor = Color.Transparent,
                Cursor = Cursors.Hand
            };
            chkShowPassword.CheckedChanged += (s, e) =>
            {
                txtPassword.PasswordChar = chkShowPassword.Checked ? '\0' : '●';
            };

            // Error label
            lblError = new Label
            {
                Text = "",
                Font = new Font("Segoe UI", 9, FontStyle.Bold),
                ForeColor = UITheme.ErrorRed,
                AutoSize = false,
                Width = 340,
                Height = 25,
                Location = new Point(30, 345),
                BackColor = Color.Transparent,
                TextAlign = ContentAlignment.MiddleCenter
            };

            // Login Button
            var btnLogin = UITheme.CreatePrimaryButton("🔑 Login", 340, 48);
            btnLogin.Location = new Point(30, 375);
            btnLogin.Font = new Font("Segoe UI", 12, FontStyle.Bold);
            btnLogin.Click += BtnLogin_Click;

            // Forgot Password
            var btnForgot = new LinkLabel
            {
                Text = "Forgot Password?",
                Location = new Point(30, 435),
                AutoSize = true,
                Font = new Font("Segoe UI", 9),
                LinkColor = UITheme.Yellow,
                BackColor = Color.Transparent
            };
            btnForgot.Click += (s, e) =>
            {
                MessageBox.Show("Please contact admin at admin@carrental.com to reset your password.",
                    "Forgot Password", MessageBoxButtons.OK, MessageBoxIcon.Information);
            };

            // Signup link
            var signupPanel = new FlowLayoutPanel
            {
                Location = new Point(80, 460),
                AutoSize = true,
                BackColor = Color.Transparent
            };
            var lblSignupText = new Label
            {
                Text = "Don't have an account?",
                Font = new Font("Segoe UI", 9),
                ForeColor = UITheme.SubText,
                AutoSize = true,
                BackColor = Color.Transparent
            };
            var lnkSignup = new LinkLabel
            {
                Text = "Sign Up",
                Font = new Font("Segoe UI", 9, FontStyle.Bold),
                LinkColor = UITheme.Yellow,
                AutoSize = true,
                BackColor = Color.Transparent
            };
            lnkSignup.Click += (s, e) => { this.Close(); new SignupForm().ShowDialog(); };
            signupPanel.Controls.AddRange(new Control[] { lblSignupText, lnkSignup });

            // Admin login link
            var lnkAdmin = new LinkLabel
            {
                Text = "🔧 Admin Login",
                Location = new Point(155, 488),
                AutoSize = true,
                Font = new Font("Segoe UI", 9),
                LinkColor = Color.FromArgb(150, 170, 210),
                BackColor = Color.Transparent
            };
            lnkAdmin.Click += (s, e) => { this.Close(); new AdminLoginForm().ShowDialog(); };

            card.Controls.AddRange(new Control[] {
                iconLabel, titleLabel, subtitleLabel,
                lblEmail, txtEmail,
                lblPass, txtPassword, chkShowPassword,
                lblError, btnLogin, btnForgot, signupPanel, lnkAdmin
            });

            this.Controls.Add(card);

            // Enter key triggers login
            this.KeyPreview = true;
            this.KeyDown += (s, e) => { if (e.KeyCode == Keys.Enter) BtnLogin_Click(s, e); };
        }

        private void BtnLogin_Click(object? sender, EventArgs e)
        {
            string email = txtEmail.Text.Trim();
            string password = txtPassword.Text.Trim();

            if (email == "" || email == "Enter your email" || password == "")
            {
                lblError.Text = "⚠️ Please fill all fields!";
                return;
            }

            var user = DataHelper.AuthenticateUser(email, password);
            if (user != null)
            {
                AppState.CurrentUser = user;
                lblError.ForeColor = UITheme.SuccessGreen;
                lblError.Text = "✅ Login successful!";

                var t = new System.Windows.Forms.Timer { Interval = 800 };
                t.Tick += (ts, te) =>
                {
                    t.Stop();
                    this.DialogResult = DialogResult.OK;
                    this.Close();
                    new ClientDashboard().Show();
                };
                t.Start();
            }
            else
            {
                lblError.ForeColor = UITheme.ErrorRed;
                lblError.Text = "❌ Invalid email or password!";
                txtPassword.Clear();

                // Shake animation
                int origX = this.Location.X;
                var shake = new System.Windows.Forms.Timer { Interval = 30 };
                int shakeCount = 0;
                shake.Tick += (ts, te) =>
                {
                    this.Location = new Point(origX + (shakeCount % 2 == 0 ? 8 : -8), this.Location.Y);
                    if (++shakeCount >= 8) { shake.Stop(); this.Location = new Point(origX, this.Location.Y); }
                };
                shake.Start();
            }
        }
    }
}

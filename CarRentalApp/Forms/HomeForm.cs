using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;
using CarRentalManagementSystem.Helpers;
using CarRentalManagementSystem.Models;

namespace CarRentalManagementSystem.Forms
{
    public class HomeForm : Form
    {
        private Panel topNavPanel = null!;
        private Panel heroPanel = null!;
        private Panel featuredCarsPanel = null!;
        private FlowLayoutPanel carsFlowPanel = null!;
        private Panel footerPanel = null!;

        public HomeForm()
        {
            DataHelper.Load();
            InitializeComponent();
            BuildUI();
        }

        private void InitializeComponent()
        {
            this.Text = "Car Rental Management System";
            this.Size = new Size(1280, 900);
            this.StartPosition = FormStartPosition.CenterScreen;
            this.BackColor = UITheme.DarkBlue;
            this.FormBorderStyle = FormBorderStyle.Sizable;
            this.MaximizeBox = true;
            this.MinimumSize = new Size(1024, 700);
            this.Icon = SystemIcons.Application;
        }

        private void BuildUI()
        {
            BuildTopNav();
            BuildHeroSection();
            BuildFeaturedCarsSection();
            BuildFooter();

            // Main scroll container
            var mainScroll = new Panel
            {
                Dock = DockStyle.Fill,
                AutoScroll = true,
                BackColor = UITheme.DarkBlue
            };

            var contentPanel = new Panel
            {
                Width = this.Width,
                BackColor = UITheme.DarkBlue,
                AutoSize = true,
                AutoSizeMode = AutoSizeMode.GrowAndShrink
            };

            heroPanel.Top = 0;
            featuredCarsPanel.Top = heroPanel.Height;
            footerPanel.Top = heroPanel.Height + featuredCarsPanel.Height;

            contentPanel.Controls.Add(heroPanel);
            contentPanel.Controls.Add(featuredCarsPanel);
            contentPanel.Controls.Add(footerPanel);

            mainScroll.Controls.Add(contentPanel);

            this.Controls.Add(topNavPanel);
            this.Controls.Add(mainScroll);
            topNavPanel.Dock = DockStyle.Top;
            mainScroll.BringToFront();
        }

        private void BuildTopNav()
        {
            topNavPanel = new Panel
            {
                Height = 70,
                Dock = DockStyle.Top,
                BackColor = UITheme.PanelBg
            };
            topNavPanel.Paint += (s, e) =>
            {
                UITheme.DrawGradientBackground(e, topNavPanel, UITheme.PanelBg, UITheme.MidBlue, 0);
                // Bottom border
                e.Graphics.DrawLine(new Pen(UITheme.Yellow, 2), 0, topNavPanel.Height - 1, topNavPanel.Width, topNavPanel.Height - 1);
            };

            // Logo/Brand
            var logoLabel = new Label
            {
                Text = "🚗 CarRent India",
                ForeColor = UITheme.Yellow,
                Font = new Font("Segoe UI", 18, FontStyle.Bold),
                AutoSize = true,
                BackColor = Color.Transparent,
                Location = new Point(20, 18)
            };
            topNavPanel.Controls.Add(logoLabel);

            // Nav Buttons
            int btnX = this.Width - 440;
            var btnViewCars = UITheme.CreateSecondaryButton("🚙 View Cars", 130, 40);
            btnViewCars.Location = new Point(btnX, 15);
            btnViewCars.Click += (s, e) => ScrollToCars();

            var btnLogin = UITheme.CreatePrimaryButton("🔑 Login", 130, 40);
            btnLogin.Location = new Point(btnX + 145, 15);
            btnLogin.Click += (s, e) => OpenLogin();

            var btnSignup = UITheme.CreateSecondaryButton("📝 Sign Up", 130, 40);
            btnSignup.Location = new Point(btnX + 290, 15);
            btnSignup.Click += (s, e) => OpenSignup();

            topNavPanel.Controls.AddRange(new Control[] { btnViewCars, btnLogin, btnSignup });

            topNavPanel.Resize += (s, e) =>
            {
                int x = topNavPanel.Width - 440;
                btnViewCars.Location = new Point(x, 15);
                btnLogin.Location = new Point(x + 145, 15);
                btnSignup.Location = new Point(x + 290, 15);
            };
        }

        private void BuildHeroSection()
        {
            heroPanel = new Panel
            {
                Width = this.Width,
                Height = 450,
                BackColor = Color.Transparent
            };
            heroPanel.Paint += (s, e) =>
            {
                // Gradient BG
                using var brush = new LinearGradientBrush(
                    new Rectangle(0, 0, heroPanel.Width, heroPanel.Height),
                    UITheme.PanelBg, UITheme.MidBlue, 135f);
                e.Graphics.FillRectangle(brush, 0, 0, heroPanel.Width, heroPanel.Height);

                // Decorative circles
                using var alphaBrush = new SolidBrush(Color.FromArgb(20, UITheme.Yellow));
                e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;
                e.Graphics.FillEllipse(alphaBrush, heroPanel.Width - 300, -100, 400, 400);
                e.Graphics.FillEllipse(alphaBrush, -80, 200, 250, 250);

                // Car silhouette decoration
                using var carBrush = new SolidBrush(Color.FromArgb(15, UITheme.AccentBlue));
                e.Graphics.FillRectangle(carBrush, heroPanel.Width - 600, 100, 550, 250);
            };

            // Title
            var titleLabel = new Label
            {
                Text = "Car Rental Management System",
                Font = new Font("Segoe UI", 30, FontStyle.Bold),
                ForeColor = UITheme.White,
                AutoSize = false,
                Width = 700,
                Height = 80,
                Location = new Point(60, 80),
                BackColor = Color.Transparent
            };

            // Subtitle
            var subtitleLabel = new Label
            {
                Text = "Find your perfect ride across India 🇮🇳",
                Font = new Font("Segoe UI", 14, FontStyle.Regular),
                ForeColor = UITheme.Yellow,
                AutoSize = true,
                Location = new Point(62, 165),
                BackColor = Color.Transparent
            };

            // Description
            var descLabel = new Label
            {
                Text = "Premium cars at affordable prices. Book online, drive anywhere.\nFrom hatchbacks to luxury SUVs — we have it all.",
                Font = new Font("Segoe UI", 11, FontStyle.Regular),
                ForeColor = Color.FromArgb(180, 200, 230),
                AutoSize = false,
                Width = 550,
                Height = 60,
                Location = new Point(62, 205),
                BackColor = Color.Transparent
            };

            // CTA Buttons
            var btnExplore = UITheme.CreatePrimaryButton("🚗 Explore Cars", 200, 50);
            btnExplore.Location = new Point(62, 290);
            btnExplore.Font = new Font("Segoe UI", 12, FontStyle.Bold);
            btnExplore.Click += (s, e) => ScrollToCars();

            var btnBookNow = UITheme.CreateSecondaryButton("📋 Book Now", 200, 50);
            btnBookNow.Location = new Point(280, 290);
            btnBookNow.Font = new Font("Segoe UI", 12, FontStyle.Bold);
            btnBookNow.Click += (s, e) => OpenLogin();

            // Stats panel
            var statsPanel = new Panel
            {
                Location = new Point(62, 370),
                Width = 600,
                Height = 50,
                BackColor = Color.Transparent
            };
            AddStatLabel(statsPanel, "🚗 50+ Cars", 0);
            AddStatLabel(statsPanel, "⭐ 4.9 Rating", 160);
            AddStatLabel(statsPanel, "✅ 10K+ Bookings", 320);

            // Car emoji decoration
            var carDecoLabel = new Label
            {
                Text = "🚗",
                Font = new Font("Segoe UI", 100),
                Location = new Point(heroPanel.Width - 380, 80),
                AutoSize = true,
                BackColor = Color.Transparent
            };

            heroPanel.Controls.AddRange(new Control[] {
                titleLabel, subtitleLabel, descLabel,
                btnExplore, btnBookNow, statsPanel, carDecoLabel
            });

            heroPanel.Resize += (s, e) =>
            {
                carDecoLabel.Location = new Point(heroPanel.Width - 380, 80);
            };
        }

        private void AddStatLabel(Panel parent, string text, int x)
        {
            parent.Controls.Add(new Label
            {
                Text = text,
                Font = new Font("Segoe UI", 11, FontStyle.Bold),
                ForeColor = UITheme.Yellow,
                AutoSize = true,
                Location = new Point(x, 10),
                BackColor = Color.Transparent
            });
        }

        private void BuildFeaturedCarsSection()
        {
            featuredCarsPanel = new Panel
            {
                Width = this.Width,
                BackColor = UITheme.DarkBlue,
                Padding = new Padding(40, 20, 40, 30)
            };
            featuredCarsPanel.Paint += (s, e) =>
            {
                using var brush = new LinearGradientBrush(
                    new Rectangle(0, 0, featuredCarsPanel.Width, featuredCarsPanel.Height),
                    UITheme.DarkBlue, UITheme.PanelBg, 180f);
                e.Graphics.FillRectangle(brush, 0, 0, featuredCarsPanel.Width, featuredCarsPanel.Height);
            };

            // Section Title
            var sectionTitle = new Label
            {
                Text = "🏆 Featured Cars",
                Font = new Font("Segoe UI", 20, FontStyle.Bold),
                ForeColor = UITheme.White,
                AutoSize = true,
                Location = new Point(40, 25),
                BackColor = Color.Transparent
            };

            var sectionSubtitle = new Label
            {
                Text = "Popular choices for Indian roads",
                Font = new Font("Segoe UI", 11),
                ForeColor = UITheme.SubText,
                AutoSize = true,
                Location = new Point(42, 55),
                BackColor = Color.Transparent
            };

            var divider = new Panel
            {
                Location = new Point(40, 80),
                Width = 60,
                Height = 3,
                BackColor = UITheme.Yellow
            };

            carsFlowPanel = new FlowLayoutPanel
            {
                Location = new Point(30, 100),
                Width = featuredCarsPanel.Width - 60,
                AutoSize = true,
                AutoSizeMode = AutoSizeMode.GrowAndShrink,
                FlowDirection = FlowDirection.LeftToRight,
                WrapContents = true,
                BackColor = Color.Transparent,
                Padding = new Padding(0),
                Margin = new Padding(0)
            };

            LoadCarCards();

            featuredCarsPanel.Controls.AddRange(new Control[] {
                sectionTitle, sectionSubtitle, divider, carsFlowPanel
            });

            featuredCarsPanel.Height = 110 + carsFlowPanel.PreferredSize.Height + 50;
            featuredCarsPanel.Resize += (s, e) =>
            {
                carsFlowPanel.Width = featuredCarsPanel.Width - 60;
                featuredCarsPanel.Height = 110 + carsFlowPanel.PreferredSize.Height + 50;
            };
        }

        private void LoadCarCards()
        {
            carsFlowPanel.Controls.Clear();
            var cars = DataHelper.Data.Cars;
            string[] emojis = { "🚗", "🚙", "🏎️", "🚐", "🚌", "🛻", "🚕", "🚓" };
            string[] colors = { "#E74C3C", "#3498DB", "#2ECC71", "#E67E22", "#9B59B6", "#1ABC9C", "#F39C12", "#E91E63" };

            for (int i = 0; i < cars.Count; i++)
            {
                var car = cars[i];
                var card = CreateCarCard(car, emojis[i % emojis.Length], colors[i % colors.Length]);
                carsFlowPanel.Controls.Add(card);
            }
        }

        private Panel CreateCarCard(Car car, string emoji, string colorHex)
        {
            var cardColor = ColorTranslator.FromHtml(colorHex);
            var card = new Panel
            {
                Width = 230,
                Height = 310,
                Margin = new Padding(10),
                BackColor = UITheme.CardBg,
                Cursor = Cursors.Hand
            };
            UITheme.AddRoundedCornersToPanel(card, 12);

            // Color header strip
            var headerStrip = new Panel
            {
                Dock = DockStyle.Top,
                Height = 110,
                BackColor = Color.FromArgb(30, cardColor.R, cardColor.G, cardColor.B)
            };
            headerStrip.Paint += (s, e) =>
            {
                e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;
                using var brush = new LinearGradientBrush(
                    new Rectangle(0, 0, headerStrip.Width, headerStrip.Height),
                    Color.FromArgb(60, cardColor.R, cardColor.G, cardColor.B),
                    Color.FromArgb(20, cardColor.R, cardColor.G, cardColor.B),
                    90f);
                e.Graphics.FillRectangle(brush, 0, 0, headerStrip.Width, headerStrip.Height);
            };

            // Car emoji
            var emojiLabel = new Label
            {
                Text = emoji,
                Font = new Font("Segoe UI Emoji", 42),
                Location = new Point(70, 8),
                AutoSize = true,
                BackColor = Color.Transparent
            };

            // Status badge
            var statusBadge = new Label
            {
                Text = car.IsAvailable ? "✅ Available" : "❌ Booked",
                Font = new Font("Segoe UI", 7, FontStyle.Bold),
                BackColor = car.IsAvailable ? Color.FromArgb(40, 167, 69) : Color.FromArgb(220, 53, 69),
                ForeColor = Color.White,
                AutoSize = true,
                Padding = new Padding(5, 2, 5, 2),
                Location = new Point(10, 85)
            };

            headerStrip.Controls.AddRange(new Control[] { emojiLabel, statusBadge });

            // Car Name
            var nameLabel = new Label
            {
                Text = car.Name,
                Font = new Font("Segoe UI", 11, FontStyle.Bold),
                ForeColor = UITheme.White,
                Location = new Point(10, 120),
                Width = 210,
                Height = 40,
                BackColor = Color.Transparent
            };

            // Details
            var detailsLabel = new Label
            {
                Text = $"⛽ {car.FuelType}   👥 {car.SeatingCapacity} seats",
                Font = new Font("Segoe UI", 8),
                ForeColor = UITheme.SubText,
                Location = new Point(10, 162),
                AutoSize = true,
                BackColor = Color.Transparent
            };

            // Price
            var priceLabel = new Label
            {
                Text = $"₹{car.PricePerDay:N0}/day",
                Font = new Font("Segoe UI", 14, FontStyle.Bold),
                ForeColor = UITheme.Yellow,
                Location = new Point(10, 185),
                AutoSize = true,
                BackColor = Color.Transparent
            };

            // Description
            var descLabel = new Label
            {
                Text = car.Description,
                Font = new Font("Segoe UI", 8),
                ForeColor = Color.FromArgb(140, 160, 200),
                Location = new Point(10, 215),
                Width = 210,
                Height = 35,
                BackColor = Color.Transparent
            };

            // Rent Button
            var rentBtn = UITheme.CreatePrimaryButton("🚗 Rent Now", 210, 36);
            rentBtn.Location = new Point(10, 263);
            rentBtn.Font = new Font("Segoe UI", 9, FontStyle.Bold);
            rentBtn.Click += (s, e) => OnRentClick(car);

            card.Controls.AddRange(new Control[] {
                headerStrip, nameLabel, detailsLabel, priceLabel, descLabel, rentBtn
            });

            // Hover effect
            card.MouseEnter += (s, e) => card.BackColor = Color.FromArgb(22, 50, 100);
            card.MouseLeave += (s, e) => card.BackColor = UITheme.CardBg;

            return card;
        }

        private void OnRentClick(Car car)
        {
            if (AppState.CurrentUser == null)
            {
                var result = MessageBox.Show(
                    $"You need to login to rent {car.Name}.\n\nDo you want to login now?",
                    "Login Required", MessageBoxButtons.YesNo, MessageBoxIcon.Information);
                if (result == DialogResult.Yes)
                    OpenLogin();
            }
            else
            {
                AppState.SelectedCar = car;
                new BookingForm().ShowDialog();
            }
        }

        private void BuildFooter()
        {
            footerPanel = new Panel
            {
                Width = this.Width,
                Height = 80,
                BackColor = UITheme.PanelBg
            };
            footerPanel.Paint += (s, e) =>
            {
                e.Graphics.DrawLine(new Pen(UITheme.Yellow, 1), 0, 0, footerPanel.Width, 0);
            };

            var footerText = new Label
            {
                Text = "© 2025 CarRent India • All Rights Reserved • 🚗 Drive Smart, Drive Safe",
                Font = new Font("Segoe UI", 10),
                ForeColor = UITheme.SubText,
                AutoSize = true,
                BackColor = Color.Transparent
            };
            footerPanel.Controls.Add(footerText);

            footerPanel.Layout += (s, e) =>
            {
                footerText.Location = new Point(
                    (footerPanel.Width - footerText.Width) / 2,
                    (footerPanel.Height - footerText.Height) / 2);
            };
        }

        private void ScrollToCars()
        {
            // Just flash the featured section briefly
            featuredCarsPanel.BackColor = Color.FromArgb(20, 40, 90);
            var t = new System.Windows.Forms.Timer { Interval = 300 };
            t.Tick += (s, e) => { featuredCarsPanel.Invalidate(); t.Stop(); };
            t.Start();
        }

        private void OpenLogin()
        {
            var loginForm = new LoginForm();
            loginForm.ShowDialog(this);
            // Refresh cards after login
            LoadCarCards();
        }

        private void OpenSignup()
        {
            new SignupForm().ShowDialog(this);
        }
    }
}

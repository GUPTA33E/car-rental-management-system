using System;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Linq;
using System.Windows.Forms;
using CarRentalManagementSystem.Helpers;
using CarRentalManagementSystem.Models;

namespace CarRentalManagementSystem.Forms
{
    public class ClientDashboard : Form
    {
        private Panel sidebarPanel = null!;
        private Panel contentArea = null!;
        private string activeSection = "cars";
        private Label welcomeUserLabel = null!;

        public ClientDashboard()
        {
            InitializeComponent();
            BuildLayout();
            ShowCarsSection();
        }

        private void InitializeComponent()
        {
            this.Text = $"Client Dashboard - {AppState.CurrentUser?.FullName ?? ""}";
            this.Size = new Size(1300, 820);
            this.StartPosition = FormStartPosition.CenterScreen;
            this.BackColor = UITheme.DarkBlue;
            this.MinimumSize = new Size(1100, 650);
        }

        private void BuildLayout()
        {
            BuildSidebar();
            BuildContentArea();
        }

        private void BuildSidebar()
        {
            sidebarPanel = new Panel
            {
                Width = 230,
                Dock = DockStyle.Left,
                BackColor = UITheme.PanelBg
            };
            sidebarPanel.Paint += (s, e) =>
            {
                UITheme.DrawGradientBackground(e, sidebarPanel, UITheme.PanelBg, Color.FromArgb(5, 12, 35), 180f);
                // Right border
                e.Graphics.DrawLine(new Pen(UITheme.Yellow, 1), sidebarPanel.Width - 1, 0, sidebarPanel.Width - 1, sidebarPanel.Height);
            };

            // Logo
            var logoPanel = new Panel
            {
                Dock = DockStyle.Top,
                Height = 100,
                BackColor = Color.Transparent
            };
            logoPanel.Paint += (s, e) =>
            {
                UITheme.DrawGradientBackground(e, logoPanel, UITheme.MidBlue, UITheme.PanelBg, 180f);
                using var pen = new Pen(UITheme.Yellow, 2);
                e.Graphics.DrawLine(pen, 0, logoPanel.Height - 1, logoPanel.Width, logoPanel.Height - 1);
            };
            var logoLbl = new Label
            {
                Text = "🚗 CarRent",
                Font = new Font("Segoe UI", 16, FontStyle.Bold),
                ForeColor = UITheme.Yellow,
                AutoSize = true,
                BackColor = Color.Transparent,
                Location = new Point(25, 20)
            };
            var logoSubLbl = new Label
            {
                Text = "Management System",
                Font = new Font("Segoe UI", 8),
                ForeColor = UITheme.SubText,
                AutoSize = true,
                BackColor = Color.Transparent,
                Location = new Point(27, 52)
            };
            logoPanel.Controls.AddRange(new Control[] { logoLbl, logoSubLbl });

            // User info
            var userPanel = new Panel
            {
                Dock = DockStyle.Top,
                Height = 80,
                BackColor = Color.FromArgb(15, 35, 80),
                Padding = new Padding(15)
            };
            userPanel.Paint += (s, e) =>
            {
                using var pen = new Pen(Color.FromArgb(40, 80, 150), 1);
                e.Graphics.DrawLine(pen, 0, userPanel.Height - 1, userPanel.Width, userPanel.Height - 1);
            };
            var userIcon = new Label
            {
                Text = "👤",
                Font = new Font("Segoe UI Emoji", 22),
                AutoSize = true,
                BackColor = Color.Transparent,
                Location = new Point(15, 22)
            };
            welcomeUserLabel = new Label
            {
                Text = AppState.CurrentUser?.FullName ?? "User",
                Font = new Font("Segoe UI", 10, FontStyle.Bold),
                ForeColor = UITheme.White,
                AutoSize = false,
                Width = 155,
                BackColor = Color.Transparent,
                Location = new Point(55, 18)
            };
            var userEmailLbl = new Label
            {
                Text = AppState.CurrentUser?.Email ?? "",
                Font = new Font("Segoe UI", 7),
                ForeColor = UITheme.SubText,
                AutoSize = false,
                Width = 155,
                BackColor = Color.Transparent,
                Location = new Point(55, 42)
            };
            userPanel.Controls.AddRange(new Control[] { userIcon, welcomeUserLabel, userEmailLbl });

            // Nav items
            var navContainer = new Panel
            {
                Dock = DockStyle.Fill,
                BackColor = Color.Transparent,
                Padding = new Padding(10, 15, 10, 10)
            };

            string[] navItems = {
                "🚗 Available Cars",
                "📋 Book a Car",
                "📦 My Bookings",
                "💳 Payment",
                "🚪 Logout"
            };
            string[] sections = { "cars", "cars", "bookings", "payment", "logout" };

            int navY = 15;
            for (int i = 0; i < navItems.Length; i++)
            {
                var idx = i;
                var navBtn = new Button
                {
                    Text = navItems[i],
                    Width = 200,
                    Height = 48,
                    Location = new Point(5, navY),
                    FlatStyle = FlatStyle.Flat,
                    BackColor = Color.Transparent,
                    ForeColor = UITheme.White,
                    Font = new Font("Segoe UI", 10),
                    TextAlign = ContentAlignment.MiddleLeft,
                    Padding = new Padding(10, 0, 0, 0),
                    Cursor = Cursors.Hand
                };
                navBtn.FlatAppearance.BorderSize = 0;
                navBtn.FlatAppearance.MouseOverBackColor = Color.FromArgb(30, 70, 150);

                if (navItems[i].Contains("Logout"))
                {
                    navBtn.ForeColor = UITheme.ErrorRed;
                    navBtn.Click += (s, e) => DoLogout();
                }
                else
                {
                    var sec = sections[idx];
                    navBtn.Click += (s, e) =>
                    {
                        activeSection = sec;
                        if (sec == "cars") ShowCarsSection();
                        else if (sec == "bookings") ShowBookingsSection();
                        else if (sec == "payment") ShowPaymentInfoSection();
                    };
                }

                navContainer.Controls.Add(navBtn);
                navY += 55;
            }

            // Bottom version label
            var versionLbl = new Label
            {
                Text = "v1.0 © 2025 CarRent",
                Font = new Font("Segoe UI", 7),
                ForeColor = Color.FromArgb(60, 80, 120),
                AutoSize = true,
                BackColor = Color.Transparent,
                Dock = DockStyle.Bottom
            };

            sidebarPanel.Controls.Add(navContainer);
            sidebarPanel.Controls.Add(userPanel);
            sidebarPanel.Controls.Add(logoPanel);
            sidebarPanel.Controls.Add(versionLbl);

            this.Controls.Add(sidebarPanel);
        }

        private void BuildContentArea()
        {
            contentArea = new Panel
            {
                Dock = DockStyle.Fill,
                BackColor = UITheme.DarkBlue,
                Padding = new Padding(20),
                AutoScroll = true
            };
            this.Controls.Add(contentArea);
            contentArea.BringToFront();
        }

        private void SetContentTitle(string title, string subtitle = "")
        {
            contentArea.Controls.Clear();

            // Top stats bar
            var titlePanel = new Panel
            {
                Dock = DockStyle.Top,
                Height = 90,
                BackColor = UITheme.CardBg
            };
            titlePanel.Paint += (s, e) =>
            {
                UITheme.DrawGradientBackground(e, titlePanel, UITheme.CardBg, UITheme.MidBlue, 0f);
                using var pen = new Pen(UITheme.Yellow, 2);
                e.Graphics.DrawLine(pen, 0, titlePanel.Height - 1, titlePanel.Width, titlePanel.Height - 1);
            };

            var titleLbl = new Label
            {
                Text = title,
                Font = new Font("Segoe UI", 18, FontStyle.Bold),
                ForeColor = UITheme.White,
                AutoSize = true,
                BackColor = Color.Transparent,
                Location = new Point(20, 15)
            };
            var subLbl = new Label
            {
                Text = subtitle,
                Font = new Font("Segoe UI", 9),
                ForeColor = UITheme.SubText,
                AutoSize = true,
                BackColor = Color.Transparent,
                Location = new Point(22, 48)
            };
            titlePanel.Controls.AddRange(new Control[] { titleLbl, subLbl });
            contentArea.Controls.Add(titlePanel);
        }

        private void ShowCarsSection()
        {
            SetContentTitle("🚗 Available Cars", $"Browse and rent from {DataHelper.Data.Cars.Count} cars");

            var carsFlow = new FlowLayoutPanel
            {
                Dock = DockStyle.Fill,
                AutoScroll = true,
                FlowDirection = FlowDirection.LeftToRight,
                WrapContents = true,
                BackColor = Color.Transparent,
                Padding = new Padding(10)
            };

            foreach (var car in DataHelper.Data.Cars)
            {
                var card = CreateDashboardCarCard(car);
                carsFlow.Controls.Add(card);
            }

            contentArea.Controls.Add(carsFlow);
            carsFlow.BringToFront();
        }

        private Panel CreateDashboardCarCard(Car car)
        {
            string[] emojis = { "🚗", "🚙", "🏎️", "🚐", "🚌", "🛻", "🚕", "🚓" };
            string emoji = emojis[car.Id % emojis.Length];

            var card = new Panel
            {
                Width = 260,
                Height = 330,
                Margin = new Padding(10),
                BackColor = UITheme.CardBg,
                Cursor = car.IsAvailable ? Cursors.Hand : Cursors.Default
            };
            UITheme.AddRoundedCornersToPanel(card, 12);

            var headerPanel = new Panel
            {
                Dock = DockStyle.Top,
                Height = 120,
                BackColor = Color.FromArgb(20, 50, 110)
            };
            headerPanel.Paint += (s, e) =>
            {
                UITheme.DrawGradientBackground(e, headerPanel, Color.FromArgb(20, 50, 110), Color.FromArgb(10, 30, 75), 90f);
            };

            var emojiLbl = new Label { Text = emoji, Font = new Font("Segoe UI Emoji", 44), AutoSize = true, BackColor = Color.Transparent, Location = new Point(85, 5) };
            var availBadge = new Label
            {
                Text = car.IsAvailable ? "✅ Available" : "❌ Unavailable",
                Font = new Font("Segoe UI", 8, FontStyle.Bold),
                BackColor = car.IsAvailable ? Color.FromArgb(40, 167, 69) : Color.FromArgb(220, 53, 69),
                ForeColor = Color.White,
                AutoSize = true,
                Padding = new Padding(6, 2, 6, 2),
                Location = new Point(10, 90)
            };
            headerPanel.Controls.AddRange(new Control[] { emojiLbl, availBadge });

            var nameLbl = new Label
            {
                Text = car.Name,
                Font = new Font("Segoe UI", 12, FontStyle.Bold),
                ForeColor = UITheme.White,
                Location = new Point(10, 130),
                Width = 240,
                Height = 40,
                BackColor = Color.Transparent
            };

            var specLabel = new Label
            {
                Text = $"⛽ {car.FuelType}  👥 {car.SeatingCapacity} Seats  🎨 {car.Color}",
                Font = new Font("Segoe UI", 8),
                ForeColor = UITheme.SubText,
                Location = new Point(10, 170),
                AutoSize = true,
                BackColor = Color.Transparent
            };

            var yearLbl = new Label
            {
                Text = $"📅 Year: {car.Year}  🏷️ {car.Brand}",
                Font = new Font("Segoe UI", 8),
                ForeColor = UITheme.SubText,
                Location = new Point(10, 192),
                AutoSize = true,
                BackColor = Color.Transparent
            };

            var priceLbl = new Label
            {
                Text = $"₹{car.PricePerDay:N0}",
                Font = new Font("Segoe UI", 18, FontStyle.Bold),
                ForeColor = UITheme.Yellow,
                Location = new Point(10, 213),
                AutoSize = true,
                BackColor = Color.Transparent
            };
            var perDayLbl = new Label
            {
                Text = "per day",
                Font = new Font("Segoe UI", 8),
                ForeColor = UITheme.SubText,
                Location = new Point(115, 225),
                AutoSize = true,
                BackColor = Color.Transparent
            };

            var rentBtn = car.IsAvailable
                ? UITheme.CreatePrimaryButton("🚗 Book Now", 240, 40)
                : UITheme.CreateDangerButton("❌ Not Available", 240, 40);
            rentBtn.Location = new Point(10, 275);
            rentBtn.Font = new Font("Segoe UI", 10, FontStyle.Bold);

            if (car.IsAvailable)
            {
                rentBtn.Click += (s, e) =>
                {
                    AppState.SelectedCar = car;
                    new BookingForm().ShowDialog(this);
                    ShowCarsSection();
                };
            }

            card.Controls.AddRange(new Control[] {
                headerPanel, nameLbl, specLabel, yearLbl, priceLbl, perDayLbl, rentBtn
            });

            return card;
        }

        private void ShowBookingsSection()
        {
            SetContentTitle("📦 My Bookings", "All your car rental bookings");

            var myBookings = DataHelper.Data.Bookings
                .Where(b => b.UserId == AppState.CurrentUser?.Id)
                .OrderByDescending(b => b.BookingDate)
                .ToList();

            if (!myBookings.Any())
            {
                var noBookingLbl = new Label
                {
                    Text = "📭 No bookings yet.\n\nGo to 'Available Cars' to rent a car!",
                    Font = new Font("Segoe UI", 14),
                    ForeColor = UITheme.SubText,
                    AutoSize = true,
                    BackColor = Color.Transparent,
                    Location = new Point(300, 200),
                    TextAlign = ContentAlignment.MiddleCenter
                };
                contentArea.Controls.Add(noBookingLbl);
                return;
            }

            var dgv = new DataGridView
            {
                Location = new Point(10, 105),
                Width = contentArea.Width - 40,
                Height = contentArea.Height - 120,
                Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right | AnchorStyles.Bottom
            };
            UITheme.SetupDataGridView(dgv);

            dgv.Columns.Add("BookingId", "#");
            dgv.Columns.Add("CarName", "Car");
            dgv.Columns.Add("Days", "Days");
            dgv.Columns.Add("Amount", "Total (₹)");
            dgv.Columns.Add("StartDate", "From");
            dgv.Columns.Add("EndDate", "To");
            dgv.Columns.Add("Status", "Status");
            dgv.Columns.Add("PayStatus", "Payment");

            dgv.Columns["BookingId"].Width = 50;
            dgv.Columns["CarName"].FillWeight = 200;
            dgv.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;

            foreach (var b in myBookings)
            {
                int rowIdx = dgv.Rows.Add(
                    b.Id, b.CarName, b.RentalDays,
                    $"₹{b.TotalAmount:N0}", b.StartDate.ToString("dd-MM-yyyy"),
                    b.EndDate.ToString("dd-MM-yyyy"), b.Status, b.PaymentStatus);

                var row = dgv.Rows[rowIdx];
                if (b.Status == "Confirmed") row.DefaultCellStyle.ForeColor = UITheme.SuccessGreen;
                if (b.Status == "Cancelled") row.DefaultCellStyle.ForeColor = UITheme.ErrorRed;
                if (b.PaymentStatus == "Verified") row.DefaultCellStyle.ForeColor = Color.FromArgb(100, 220, 120);
            }

            contentArea.Controls.Add(dgv);
            dgv.BringToFront();
        }

        private void ShowPaymentInfoSection()
        {
            SetContentTitle("💳 Payment", "Complete your booking payment");

            var unpaidBookings = DataHelper.Data.Bookings
                .Where(b => b.UserId == AppState.CurrentUser?.Id && b.PaymentStatus == "Unpaid")
                .ToList();

            if (!unpaidBookings.Any())
            {
                var noLbl = new Label
                {
                    Text = "✅ No pending payments!\n\nAll your bookings are paid or no active bookings.",
                    Font = new Font("Segoe UI", 14),
                    ForeColor = UITheme.SuccessGreen,
                    AutoSize = true,
                    BackColor = Color.Transparent,
                    Location = new Point(250, 200)
                };
                contentArea.Controls.Add(noLbl);
                return;
            }

            var infoLbl = new Label
            {
                Text = $"You have {unpaidBookings.Count} pending payment(s). Click 'Pay' to complete payment.",
                Font = new Font("Segoe UI", 11),
                ForeColor = UITheme.Yellow,
                AutoSize = true,
                BackColor = Color.Transparent,
                Location = new Point(10, 105)
            };
            contentArea.Controls.Add(infoLbl);

            int y = 140;
            foreach (var booking in unpaidBookings)
            {
                var bookingCard = new Panel
                {
                    Location = new Point(10, y),
                    Width = contentArea.Width - 60,
                    Height = 90,
                    BackColor = UITheme.CardBg
                };
                UITheme.AddRoundedCornersToPanel(bookingCard, 8);
                bookingCard.Paint += (s, e) =>
                {
                    UITheme.DrawGradientBackground(e, bookingCard, UITheme.CardBg, UITheme.MidBlue, 0f);
                };

                var carLbl = new Label
                {
                    Text = $"🚗 {booking.CarName}",
                    Font = new Font("Segoe UI", 12, FontStyle.Bold),
                    ForeColor = UITheme.White,
                    AutoSize = true,
                    BackColor = Color.Transparent,
                    Location = new Point(15, 12)
                };
                var detailLbl = new Label
                {
                    Text = $"📅 {booking.RentalDays} days  •  ₹{booking.PricePerDay}/day  •  Total: ₹{booking.TotalAmount:N0}",
                    Font = new Font("Segoe UI", 9),
                    ForeColor = UITheme.SubText,
                    AutoSize = true,
                    BackColor = Color.Transparent,
                    Location = new Point(15, 42)
                };

                var payBtn = UITheme.CreatePrimaryButton("💳 Pay Now", 140, 36);
                payBtn.Location = new Point(bookingCard.Width - 160, 27);
                payBtn.Anchor = AnchorStyles.Right;

                var b = booking;
                payBtn.Click += (s, e) =>
                {
                    AppState.CurrentBooking = b;
                    new PaymentForm().ShowDialog(this);
                    ShowPaymentInfoSection();
                };

                bookingCard.Controls.AddRange(new Control[] { carLbl, detailLbl, payBtn });
                contentArea.Controls.Add(bookingCard);
                y += 105;
            }
        }

        private void DoLogout()
        {
            var result = MessageBox.Show("Are you sure you want to logout?",
                "Logout", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (result == DialogResult.Yes)
            {
                AppState.CurrentUser = null;
                AppState.CurrentBooking = null;
                this.Close();
            }
        }
    }
}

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
    public class AdminDashboard : Form
    {
        private Panel sidebarPanel = null!;
        private Panel contentArea = null!;
        private Label lblStatCars = null!, lblStatBookings = null!, lblStatUsers = null!, lblStatRevenue = null!;

        public AdminDashboard()
        {
            InitializeComponent();
            BuildLayout();
            ShowOverview();
        }

        private void InitializeComponent()
        {
            this.Text = "Admin Dashboard - Car Rental Management System";
            this.Size = new Size(1350, 850);
            this.StartPosition = FormStartPosition.CenterScreen;
            this.BackColor = UITheme.DarkBlue;
            this.MinimumSize = new Size(1100, 700);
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
                Width = 240,
                Dock = DockStyle.Left,
                BackColor = UITheme.PanelBg
            };
            sidebarPanel.Paint += (s, e) =>
            {
                UITheme.DrawGradientBackground(e, sidebarPanel, Color.FromArgb(5, 10, 30), Color.FromArgb(12, 28, 70), 180f);
                using var pen = new Pen(Color.FromArgb(180, 50, 50), 2);
                e.Graphics.DrawLine(pen, sidebarPanel.Width - 1, 0, sidebarPanel.Width - 1, sidebarPanel.Height);
            };

            // Logo
            var logoPanel = new Panel { Dock = DockStyle.Top, Height = 100, BackColor = Color.Transparent };
            logoPanel.Paint += (s, e) =>
            {
                UITheme.DrawGradientBackground(e, logoPanel, Color.FromArgb(15, 30, 70), Color.FromArgb(5, 12, 35), 180f);
                using var pen = new Pen(Color.FromArgb(180, 50, 50), 1);
                e.Graphics.DrawLine(pen, 0, logoPanel.Height - 1, logoPanel.Width, logoPanel.Height - 1);
            };
            var logoLbl = new Label { Text = "🔧 Admin Panel", Font = new Font("Segoe UI", 15, FontStyle.Bold), ForeColor = Color.FromArgb(220, 80, 80), AutoSize = true, BackColor = Color.Transparent, Location = new Point(15, 22) };
            var logoSub = new Label { Text = "Car Rental Management", Font = new Font("Segoe UI", 8), ForeColor = UITheme.SubText, AutoSize = true, BackColor = Color.Transparent, Location = new Point(17, 55) };
            logoPanel.Controls.AddRange(new Control[] { logoLbl, logoSub });

            // Nav items
            var navContainer = new Panel { Dock = DockStyle.Fill, BackColor = Color.Transparent, Padding = new Padding(10, 15, 10, 10) };

            string[] navItems = { "📊 Overview", "🚗 Manage Cars", "➕ Add Car", "📋 All Bookings", "✅ Verify Payments", "👥 Manage Users", "🚪 Logout" };
            string[] sections = { "overview", "cars", "addcar", "bookings", "payments", "users", "logout" };

            int navY = 15;
            for (int i = 0; i < navItems.Length; i++)
            {
                var idx = i;
                var navBtn = new Button
                {
                    Text = navItems[i],
                    Width = 210,
                    Height = 46,
                    Location = new Point(5, navY),
                    FlatStyle = FlatStyle.Flat,
                    BackColor = Color.Transparent,
                    ForeColor = navItems[i].Contains("Logout") ? UITheme.ErrorRed : UITheme.White,
                    Font = new Font("Segoe UI", 10),
                    TextAlign = ContentAlignment.MiddleLeft,
                    Padding = new Padding(10, 0, 0, 0),
                    Cursor = Cursors.Hand
                };
                navBtn.FlatAppearance.BorderSize = 0;
                navBtn.FlatAppearance.MouseOverBackColor = navItems[i].Contains("Logout")
                    ? Color.FromArgb(60, 220, 53, 69)
                    : Color.FromArgb(30, 80, 160);

                var sec = sections[idx];
                navBtn.Click += (s, e) =>
                {
                    switch (sec)
                    {
                        case "overview": ShowOverview(); break;
                        case "cars": ShowManageCars(); break;
                        case "addcar": new AddCarForm().ShowDialog(this); ShowManageCars(); break;
                        case "bookings": ShowAllBookings(); break;
                        case "payments": ShowVerifyPayments(); break;
                        case "users": ShowManageUsers(); break;
                        case "logout": DoLogout(); break;
                    }
                };
                navContainer.Controls.Add(navBtn);
                navY += 52;
            }

            sidebarPanel.Controls.Add(navContainer);
            sidebarPanel.Controls.Add(logoPanel);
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

        private void ClearContent(string title, string subtitle = "")
        {
            contentArea.Controls.Clear();
            var titlePanel = new Panel { Dock = DockStyle.Top, Height = 85, BackColor = UITheme.CardBg };
            titlePanel.Paint += (s, e) =>
            {
                UITheme.DrawGradientBackground(e, titlePanel, UITheme.CardBg, UITheme.MidBlue, 0f);
                using var pen = new Pen(Color.FromArgb(180, 50, 50), 2);
                e.Graphics.DrawLine(pen, 0, titlePanel.Height - 1, titlePanel.Width, titlePanel.Height - 1);
            };
            var ttl = new Label { Text = title, Font = new Font("Segoe UI", 18, FontStyle.Bold), ForeColor = UITheme.White, AutoSize = true, BackColor = Color.Transparent, Location = new Point(20, 12) };
            var sub = new Label { Text = subtitle, Font = new Font("Segoe UI", 9), ForeColor = UITheme.SubText, AutoSize = true, BackColor = Color.Transparent, Location = new Point(22, 48) };
            titlePanel.Controls.AddRange(new Control[] { ttl, sub });
            contentArea.Controls.Add(titlePanel);
        }

        private void ShowOverview()
        {
            ClearContent("📊 Dashboard Overview", "Summary of your Car Rental System");

            var data = DataHelper.Data;
            decimal totalRevenue = data.Bookings.Where(b => b.PaymentStatus != "Unpaid").Sum(b => b.TotalAmount);
            int pendingPayments = data.Bookings.Count(b => b.PaymentStatus == "Paid");

            // Stats cards
            var statsPanel = new FlowLayoutPanel
            {
                Location = new Point(10, 100),
                Width = contentArea.Width - 40,
                Height = 140,
                BackColor = Color.Transparent,
                FlowDirection = FlowDirection.LeftToRight,
                Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right
            };

            CreateStatCard(statsPanel, "🚗 Total Cars", data.Cars.Count.ToString(), UITheme.AccentBlue);
            CreateStatCard(statsPanel, "📋 Bookings", data.Bookings.Count.ToString(), UITheme.SuccessGreen);
            CreateStatCard(statsPanel, "👥 Users", (data.Users.Count - 1).ToString(), Color.FromArgb(130, 80, 200));
            CreateStatCard(statsPanel, "💰 Revenue", $"₹{totalRevenue:N0}", UITheme.Yellow);
            CreateStatCard(statsPanel, "⏳ Pending", pendingPayments.ToString(), UITheme.ErrorRed);

            contentArea.Controls.Add(statsPanel);
            statsPanel.BringToFront();

            // Recent bookings
            var recentTitle = new Label { Text = "📋 Recent Bookings", Font = new Font("Segoe UI", 14, FontStyle.Bold), ForeColor = UITheme.White, AutoSize = true, BackColor = Color.Transparent, Location = new Point(10, 255) };
            contentArea.Controls.Add(recentTitle);

            var dgv = new DataGridView { Location = new Point(10, 285), Width = contentArea.Width - 40, Height = 350, Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right };
            UITheme.SetupDataGridView(dgv);
            dgv.Columns.Add("Id", "#");
            dgv.Columns.Add("User", "Customer");
            dgv.Columns.Add("Car", "Car");
            dgv.Columns.Add("Days", "Days");
            dgv.Columns.Add("Amount", "Amount");
            dgv.Columns.Add("Date", "Booked On");
            dgv.Columns.Add("Status", "Status");
            dgv.Columns.Add("Payment", "Payment");

            foreach (var b in data.Bookings.OrderByDescending(b => b.BookingDate).Take(20))
            {
                int ri = dgv.Rows.Add(b.Id, b.UserName, b.CarName, b.RentalDays, $"₹{b.TotalAmount:N0}", b.BookingDate.ToString("dd-MM-yyyy"), b.Status, b.PaymentStatus);
                if (b.PaymentStatus == "Verified") dgv.Rows[ri].DefaultCellStyle.ForeColor = UITheme.SuccessGreen;
                if (b.PaymentStatus == "Paid") dgv.Rows[ri].DefaultCellStyle.ForeColor = UITheme.Yellow;
            }

            contentArea.Controls.Add(dgv);
            dgv.BringToFront();
        }

        private void CreateStatCard(FlowLayoutPanel parent, string title, string value, Color accentColor)
        {
            var card = new Panel { Width = 190, Height = 110, Margin = new Padding(8), BackColor = UITheme.CardBg };
            UITheme.AddRoundedCornersToPanel(card, 10);
            card.Paint += (s, e) =>
            {
                UITheme.DrawGradientBackground(e, card, UITheme.CardBg, UITheme.MidBlue, 120f);
                using var pen = new Pen(accentColor, 3);
                e.Graphics.DrawLine(pen, 0, card.Height - 1, card.Width, card.Height - 1);
            };

            var valLbl = new Label { Text = value, Font = new Font("Segoe UI", 24, FontStyle.Bold), ForeColor = accentColor, AutoSize = true, BackColor = Color.Transparent, Location = new Point(12, 15) };
            var titleLbl = new Label { Text = title, Font = new Font("Segoe UI", 10), ForeColor = UITheme.SubText, AutoSize = true, BackColor = Color.Transparent, Location = new Point(12, 65) };
            card.Controls.AddRange(new Control[] { valLbl, titleLbl });
            parent.Controls.Add(card);
        }

        private void ShowManageCars()
        {
            ClearContent("🚗 Manage Cars", $"Total: {DataHelper.Data.Cars.Count} cars");

            var btnAdd = UITheme.CreateSuccessButton("➕ Add New Car", 160, 40);
            btnAdd.Location = new Point(10, 100);
            btnAdd.Click += (s, e) => { new AddCarForm().ShowDialog(this); ShowManageCars(); };
            contentArea.Controls.Add(btnAdd);

            var dgv = new DataGridView { Location = new Point(10, 155), Width = contentArea.Width - 40, Height = contentArea.Height - 200, Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right | AnchorStyles.Bottom };
            UITheme.SetupDataGridView(dgv);
            dgv.ReadOnly = false;
            dgv.Columns.Add("Id", "ID");
            dgv.Columns.Add("Name", "Car Name");
            dgv.Columns.Add("Brand", "Brand");
            dgv.Columns.Add("Fuel", "Fuel");
            dgv.Columns.Add("Seats", "Seats");
            dgv.Columns.Add("Price", "₹/Day");
            dgv.Columns.Add("Available", "Available");
            dgv.Columns.Add("Year", "Year");

            foreach (var car in DataHelper.Data.Cars)
            {
                int ri = dgv.Rows.Add(car.Id, car.Name, car.Brand, car.FuelType, car.SeatingCapacity, $"₹{car.PricePerDay:N0}", car.IsAvailable ? "Yes" : "No", car.Year);
                if (!car.IsAvailable) dgv.Rows[ri].DefaultCellStyle.ForeColor = UITheme.ErrorRed;
                else dgv.Rows[ri].DefaultCellStyle.ForeColor = UITheme.SuccessGreen;
            }

            // Action buttons column
            var editCol = new DataGridViewButtonColumn { Name = "EditBtn", HeaderText = "Edit", Text = "✏️ Edit", UseColumnTextForButtonValue = true, Width = 80, FlatStyle = FlatStyle.Flat };
            var deleteCol = new DataGridViewButtonColumn { Name = "DeleteBtn", HeaderText = "Delete", Text = "🗑️ Del", UseColumnTextForButtonValue = true, Width = 80, FlatStyle = FlatStyle.Flat };
            var toggleCol = new DataGridViewButtonColumn { Name = "ToggleBtn", HeaderText = "Toggle", Text = "🔄", UseColumnTextForButtonValue = true, Width = 70, FlatStyle = FlatStyle.Flat };
            editCol.DefaultCellStyle.BackColor = UITheme.AccentBlue;
            deleteCol.DefaultCellStyle.BackColor = UITheme.ErrorRed;
            toggleCol.DefaultCellStyle.BackColor = UITheme.SuccessGreen;
            dgv.Columns.AddRange(new DataGridViewColumn[] { editCol, deleteCol, toggleCol });

            dgv.CellClick += (s, e) =>
            {
                if (e.RowIndex < 0) return;
                int carId = (int)dgv.Rows[e.RowIndex].Cells["Id"].Value;
                var car = DataHelper.Data.Cars.Find(c => c.Id == carId);
                if (car == null) return;

                if (dgv.Columns[e.ColumnIndex].Name == "DeleteBtn")
                {
                    var res = MessageBox.Show($"Delete '{car.Name}'?", "Confirm Delete", MessageBoxButtons.YesNo, MessageBoxIcon.Warning);
                    if (res == DialogResult.Yes) { DataHelper.Data.Cars.Remove(car); DataHelper.Save(); ShowManageCars(); }
                }
                else if (dgv.Columns[e.ColumnIndex].Name == "EditBtn")
                {
                    AppState.SelectedCar = car;
                    new AddCarForm(car).ShowDialog(this);
                    ShowManageCars();
                }
                else if (dgv.Columns[e.ColumnIndex].Name == "ToggleBtn")
                {
                    car.IsAvailable = !car.IsAvailable;
                    DataHelper.Save();
                    ShowManageCars();
                }
            };

            contentArea.Controls.Add(dgv);
            contentArea.Controls.Add(btnAdd);
            dgv.BringToFront();
        }

        private void ShowAllBookings()
        {
            ClearContent("📋 All Bookings", $"Total: {DataHelper.Data.Bookings.Count} bookings");

            var dgv = new DataGridView { Location = new Point(10, 100), Width = contentArea.Width - 40, Height = contentArea.Height - 120, Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right | AnchorStyles.Bottom };
            UITheme.SetupDataGridView(dgv);
            dgv.Columns.Add("Id", "#");
            dgv.Columns.Add("User", "Customer");
            dgv.Columns.Add("Email", "Email");
            dgv.Columns.Add("Car", "Car");
            dgv.Columns.Add("Days", "Days");
            dgv.Columns.Add("Amount", "Amount");
            dgv.Columns.Add("From", "From");
            dgv.Columns.Add("To", "To");
            dgv.Columns.Add("Status", "Status");
            dgv.Columns.Add("Payment", "Payment");
            dgv.Columns.Add("TxId", "Transaction ID");

            foreach (var b in DataHelper.Data.Bookings.OrderByDescending(b => b.BookingDate))
            {
                int ri = dgv.Rows.Add(b.Id, b.UserName, b.UserEmail, b.CarName, b.RentalDays, $"₹{b.TotalAmount:N0}",
                    b.StartDate.ToString("dd-MM-yy"), b.EndDate.ToString("dd-MM-yy"), b.Status, b.PaymentStatus, b.TransactionId);
                if (b.PaymentStatus == "Verified") dgv.Rows[ri].DefaultCellStyle.ForeColor = UITheme.SuccessGreen;
                else if (b.PaymentStatus == "Paid") dgv.Rows[ri].DefaultCellStyle.ForeColor = UITheme.Yellow;
                else if (b.PaymentStatus == "Unpaid") dgv.Rows[ri].DefaultCellStyle.ForeColor = UITheme.ErrorRed;
            }

            contentArea.Controls.Add(dgv);
            dgv.BringToFront();
        }

        private void ShowVerifyPayments()
        {
            var paidBookings = DataHelper.Data.Bookings.Where(b => b.PaymentStatus == "Paid").ToList();
            ClearContent("✅ Verify Payments", $"{paidBookings.Count} payments awaiting verification");

            var dgv = new DataGridView { Location = new Point(10, 100), Width = contentArea.Width - 40, Height = contentArea.Height - 180, Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right | AnchorStyles.Bottom };
            UITheme.SetupDataGridView(dgv);
            dgv.Columns.Add("Id", "#");
            dgv.Columns.Add("User", "Customer");
            dgv.Columns.Add("Car", "Car");
            dgv.Columns.Add("Amount", "Amount");
            dgv.Columns.Add("TxId", "Transaction ID");
            dgv.Columns.Add("Date", "Booking Date");
            dgv.Columns.Add("Status", "Payment Status");

            var verifyCol = new DataGridViewButtonColumn { Name = "VerifyBtn", HeaderText = "Action", Text = "✅ Verify", UseColumnTextForButtonValue = true, Width = 100, FlatStyle = FlatStyle.Flat };
            var rejectCol = new DataGridViewButtonColumn { Name = "RejectBtn", HeaderText = "Reject", Text = "❌ Reject", UseColumnTextForButtonValue = true, Width = 100, FlatStyle = FlatStyle.Flat };
            verifyCol.DefaultCellStyle.BackColor = UITheme.SuccessGreen;
            rejectCol.DefaultCellStyle.BackColor = UITheme.ErrorRed;
            dgv.Columns.AddRange(new DataGridViewColumn[] { verifyCol, rejectCol });

            foreach (var b in paidBookings)
            {
                dgv.Rows.Add(b.Id, b.UserName, b.CarName, $"₹{b.TotalAmount:N0}", b.TransactionId, b.BookingDate.ToString("dd-MM-yyyy"), b.PaymentStatus);
            }

            dgv.CellClick += (s, e) =>
            {
                if (e.RowIndex < 0) return;
                int bookingId = (int)dgv.Rows[e.RowIndex].Cells["Id"].Value;
                var booking = DataHelper.Data.Bookings.Find(b => b.Id == bookingId);
                if (booking == null) return;

                if (dgv.Columns[e.ColumnIndex].Name == "VerifyBtn")
                {
                    booking.PaymentStatus = "Verified";
                    booking.Status = "Confirmed";
                    var car = DataHelper.Data.Cars.Find(c => c.Id == booking.CarId);
                    if (car != null) car.IsAvailable = false;
                    DataHelper.Save();
                    MessageBox.Show($"Payment for Booking #{bookingId} has been verified!\nBooking is now Confirmed.", "Verified", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    ShowVerifyPayments();
                }
                else if (dgv.Columns[e.ColumnIndex].Name == "RejectBtn")
                {
                    var res = MessageBox.Show("Reject this payment?", "Confirm", MessageBoxButtons.YesNo, MessageBoxIcon.Warning);
                    if (res == DialogResult.Yes)
                    {
                        booking.PaymentStatus = "Unpaid";
                        booking.Status = "Pending";
                        booking.TransactionId = "";
                        DataHelper.Save();
                        ShowVerifyPayments();
                    }
                }
            };

            contentArea.Controls.Add(dgv);
            dgv.BringToFront();
        }

        private void ShowManageUsers()
        {
            var users = DataHelper.Data.Users.Where(u => !u.IsAdmin).ToList();
            ClearContent("👥 Manage Users", $"Total: {users.Count} registered customers");

            var dgv = new DataGridView { Location = new Point(10, 100), Width = contentArea.Width - 40, Height = contentArea.Height - 130, Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right | AnchorStyles.Bottom };
            UITheme.SetupDataGridView(dgv);
            dgv.Columns.Add("Id", "ID");
            dgv.Columns.Add("Name", "Full Name");
            dgv.Columns.Add("Email", "Email");
            dgv.Columns.Add("Phone", "Phone");
            dgv.Columns.Add("License", "Driving License");
            dgv.Columns.Add("Since", "Registered On");
            dgv.Columns.Add("Bookings", "Bookings");

            foreach (var u in users)
            {
                int bookingCount = DataHelper.Data.Bookings.Count(b => b.UserId == u.Id);
                dgv.Rows.Add(u.Id, u.FullName, u.Email, u.Phone, u.DrivingLicense, u.RegisteredOn.ToString("dd-MM-yyyy"), bookingCount);
            }

            contentArea.Controls.Add(dgv);
            dgv.BringToFront();
        }

        private void DoLogout()
        {
            var res = MessageBox.Show("Exit Admin Panel?", "Logout", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (res == DialogResult.Yes) this.Close();
        }
    }
}

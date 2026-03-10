using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;
using CarRentalManagementSystem.Helpers;
using CarRentalManagementSystem.Models;

namespace CarRentalManagementSystem.Forms
{
    public class BookingForm : Form
    {
        private Car car = null!;
        private NumericUpDown numDays = null!;
        private Label lblTotalPrice = null!;
        private DateTimePicker dtpStart = null!;
        private Label lblEndDate = null!;
        private TextBox txtNotes = null!;

        public BookingForm()
        {
            car = AppState.SelectedCar!;
            InitializeComponent();
            BuildUI();
        }

        private void InitializeComponent()
        {
            this.Text = $"Book Car - {car?.Name ?? ""}";
            this.Size = new Size(560, 680);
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
                e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;
                using var brush = new SolidBrush(Color.FromArgb(12, UITheme.Yellow));
                e.Graphics.FillEllipse(brush, -60, this.Height - 180, 250, 250);
            };

            var card = new Panel
            {
                Width = 500,
                Height = 600,
                BackColor = UITheme.CardBg,
                Location = new Point(30, 30)
            };
            UITheme.AddRoundedCornersToPanel(card, 16);
            card.Paint += (s, e) =>
            {
                UITheme.DrawGradientBackground(e, card, UITheme.CardBg, UITheme.MidBlue, 160f);
                using var pen = new Pen(UITheme.Yellow, 3);
                e.Graphics.DrawLine(pen, 0, 0, card.Width, 0);
            };

            // Header
            var headerPanel = new Panel { Location = new Point(0, 0), Width = 500, Height = 90, BackColor = Color.Transparent };
            headerPanel.Paint += (s, e) =>
            {
                UITheme.DrawGradientBackground(e, headerPanel, Color.FromArgb(15, 40, 100), UITheme.CardBg, 180f);
            };
            var headerIcon = new Label { Text = "📋", Font = new Font("Segoe UI Emoji", 28), AutoSize = true, BackColor = Color.Transparent, Location = new Point(20, 20) };
            var headerTitle = UITheme.CreateLabel("Book Your Car", UITheme.White, new Font("Segoe UI", 18, FontStyle.Bold));
            headerTitle.Location = new Point(70, 18);
            var headerSub = UITheme.CreateLabel($"Confirm rental of {car.Name}", UITheme.Yellow, new Font("Segoe UI", 9));
            headerSub.Location = new Point(72, 52);
            headerPanel.Controls.AddRange(new Control[] { headerIcon, headerTitle, headerSub });
            card.Controls.Add(headerPanel);

            int y = 105;

            // Car summary card
            var carSummary = new Panel { Location = new Point(20, y), Width = 460, Height = 90, BackColor = Color.FromArgb(15, 40, 100) };
            UITheme.AddRoundedCornersToPanel(carSummary, 10);
            carSummary.Paint += (s, e) =>
            {
                UITheme.DrawGradientBackground(e, carSummary, Color.FromArgb(15, 40, 100), Color.FromArgb(8, 22, 60), 0f);
            };
            var carLbl = new Label { Text = $"🚗 {car.Name}", Font = new Font("Segoe UI", 13, FontStyle.Bold), ForeColor = UITheme.White, AutoSize = true, BackColor = Color.Transparent, Location = new Point(15, 12) };
            var carSpecs = new Label { Text = $"⛽ {car.FuelType}  •  👥 {car.SeatingCapacity} Seats  •  📅 {car.Year}", Font = new Font("Segoe UI", 9), ForeColor = UITheme.SubText, AutoSize = true, BackColor = Color.Transparent, Location = new Point(15, 40) };
            var carPrice = new Label { Text = $"₹{car.PricePerDay:N0} / day", Font = new Font("Segoe UI", 12, FontStyle.Bold), ForeColor = UITheme.Yellow, AutoSize = true, BackColor = Color.Transparent, Location = new Point(320, 30) };
            carSummary.Controls.AddRange(new Control[] { carLbl, carSpecs, carPrice });
            card.Controls.Add(carSummary);
            y += 105;

            // Start Date
            AddFieldLabel(card, "📅 Pickup Date", y); y += 24;
            dtpStart = new DateTimePicker
            {
                Location = new Point(20, y),
                Width = 460,
                Height = 35,
                BackColor = UITheme.InputBg,
                ForeColor = UITheme.White,
                Font = new Font("Segoe UI", 11),
                MinDate = DateTime.Today,
                Value = DateTime.Today,
                CalendarMonthBackground = UITheme.CardBg,
                CalendarForeColor = UITheme.White,
                CalendarTrailingForeColor = UITheme.SubText
            };
            dtpStart.ValueChanged += RecalcEndDate;
            card.Controls.Add(dtpStart);
            y += 50;

            // Number of days
            AddFieldLabel(card, "🗓️ Rental Days", y); y += 24;
            numDays = new NumericUpDown
            {
                Location = new Point(20, y),
                Width = 460,
                Height = 40,
                Minimum = 1,
                Maximum = 365,
                Value = 1,
                BackColor = UITheme.InputBg,
                ForeColor = UITheme.White,
                Font = new Font("Segoe UI", 12),
                BorderStyle = BorderStyle.FixedSingle
            };
            numDays.ValueChanged += (s, e) =>
            {
                RecalcEndDate(s, e);
                RecalcTotal();
            };
            card.Controls.Add(numDays);
            y += 50;

            // Return Date
            AddFieldLabel(card, "📅 Return Date (Auto)", y); y += 24;
            lblEndDate = UITheme.CreateLabel(DateTime.Today.AddDays(1).ToString("dd-MM-yyyy (dddd)"), UITheme.Yellow, new Font("Segoe UI", 11, FontStyle.Bold));
            lblEndDate.Location = new Point(20, y);
            card.Controls.Add(lblEndDate);
            y += 40;

            // Divider
            var divider = new Panel { Location = new Point(20, y), Width = 460, Height = 1, BackColor = Color.FromArgb(40, 80, 150) };
            card.Controls.Add(divider);
            y += 15;

            // Price summary
            var priceSummaryPanel = new Panel { Location = new Point(20, y), Width = 460, Height = 110, BackColor = Color.FromArgb(10, 30, 80) };
            UITheme.AddRoundedCornersToPanel(priceSummaryPanel, 10);

            var priceHeading = UITheme.CreateLabel("💰 Price Breakdown", UITheme.White, new Font("Segoe UI", 10, FontStyle.Bold));
            priceHeading.Location = new Point(15, 10);

            var lblDayPriceInfo = UITheme.CreateLabel($"Price per day:  ₹{car.PricePerDay:N0}", UITheme.SubText, new Font("Segoe UI", 10));
            lblDayPriceInfo.Location = new Point(15, 35);

            var lblDaysInfo = UITheme.CreateLabel("Rental days:  1", UITheme.SubText, new Font("Segoe UI", 10));
            lblDaysInfo.Name = "lblDaysInfo";
            lblDaysInfo.Location = new Point(15, 57);

            lblTotalPrice = new Label
            {
                Text = $"TOTAL:  ₹{car.PricePerDay:N0}",
                Font = new Font("Segoe UI", 14, FontStyle.Bold),
                ForeColor = UITheme.Yellow,
                AutoSize = true,
                BackColor = Color.Transparent,
                Location = new Point(15, 80)
            };

            priceSummaryPanel.Controls.AddRange(new Control[] { priceHeading, lblDayPriceInfo, lblDaysInfo, lblTotalPrice });
            card.Controls.Add(priceSummaryPanel);
            y += 125;

            // Confirm Button
            var btnProceed = UITheme.CreatePrimaryButton("✅ Proceed to Payment →", 460, 52);
            btnProceed.Location = new Point(20, y);
            btnProceed.Font = new Font("Segoe UI", 12, FontStyle.Bold);
            btnProceed.Click += BtnProceed_Click;
            card.Controls.Add(btnProceed);

            // Update days info label on change
            numDays.ValueChanged += (s, e) =>
            {
                lblDaysInfo.Text = $"Rental days:  {numDays.Value}";
            };

            this.Controls.Add(card);
        }

        private void AddFieldLabel(Panel parent, string text, int y)
        {
            var lbl = UITheme.CreateLabel(text, UITheme.SubText, new Font("Segoe UI", 9, FontStyle.Bold));
            lbl.Location = new Point(20, y);
            parent.Controls.Add(lbl);
        }

        private void RecalcEndDate(object? sender, EventArgs e)
        {
            var endDate = dtpStart.Value.AddDays((int)numDays.Value);
            lblEndDate.Text = endDate.ToString("dd-MM-yyyy (dddd)");
        }

        private void RecalcTotal()
        {
            decimal total = car.PricePerDay * (int)numDays.Value;
            lblTotalPrice.Text = $"TOTAL:  ₹{total:N0}";
        }

        private void BtnProceed_Click(object? sender, EventArgs e)
        {
            int days = (int)numDays.Value;
            decimal total = car.PricePerDay * days;

            var booking = new Booking
            {
                Id = DataHelper.GetNextBookingId(),
                UserId = AppState.CurrentUser!.Id,
                UserName = AppState.CurrentUser.FullName,
                UserEmail = AppState.CurrentUser.Email,
                CarId = car.Id,
                CarName = car.Name,
                PricePerDay = car.PricePerDay,
                RentalDays = days,
                TotalAmount = total,
                BookingDate = DateTime.Now,
                StartDate = dtpStart.Value,
                EndDate = dtpStart.Value.AddDays(days),
                Status = "Pending",
                PaymentStatus = "Unpaid"
            };

            DataHelper.Data.Bookings.Add(booking);
            // Mark car unavailable temporarily
            car.IsAvailable = false;
            DataHelper.Save();

            AppState.CurrentBooking = booking;
            this.DialogResult = DialogResult.OK;
            this.Close();
            new PaymentForm().ShowDialog();
        }
    }
}

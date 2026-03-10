using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.IO;
using System.Windows.Forms;
using CarRentalManagementSystem.Helpers;
using CarRentalManagementSystem.Models;
using QRCoder;

namespace CarRentalManagementSystem.Forms
{
    public class PaymentForm : Form
    {
        private Booking booking = null!;
        private TextBox txtTransactionId = null!;
        private Label lblScreenshotPath = null!;
        private string screenshotPath = "";
        private PictureBox pbQr = null!;

        public PaymentForm()
        {
            booking = AppState.CurrentBooking!;
            InitializeComponent();
            BuildUI();
            GenerateQRCode();
        }

        private void InitializeComponent()
        {
            this.Text = "Payment - Car Rental";
            this.Size = new Size(620, 750);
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
                UITheme.DrawGradientBackground(e, this, UITheme.PanelBg, Color.FromArgb(5, 12, 40), 135f);
            };

            var scroll = new Panel
            {
                Dock = DockStyle.Fill,
                AutoScroll = true,
                BackColor = Color.Transparent
            };

            var mainCard = new Panel
            {
                Width = 560,
                Height = 690,
                BackColor = UITheme.CardBg,
                Location = new Point(30, 25)
            };
            UITheme.AddRoundedCornersToPanel(mainCard, 16);
            mainCard.Paint += (s, e) =>
            {
                UITheme.DrawGradientBackground(e, mainCard, UITheme.CardBg, UITheme.MidBlue, 150f);
                using var pen = new Pen(UITheme.Yellow, 3);
                e.Graphics.DrawLine(pen, 0, 0, mainCard.Width, 0);
            };

            // Header
            var hdrPanel = new Panel { Width = 560, Height = 75, BackColor = Color.Transparent, Location = new Point(0, 0) };
            hdrPanel.Paint += (s, e) => UITheme.DrawGradientBackground(e, hdrPanel, Color.FromArgb(15, 40, 100), UITheme.CardBg, 180f);
            var hdrIcon = new Label { Text = "💳", Font = new Font("Segoe UI Emoji", 28), AutoSize = true, BackColor = Color.Transparent, Location = new Point(20, 12) };
            var hdrTitle = UITheme.CreateLabel("Complete Payment", UITheme.White, new Font("Segoe UI", 18, FontStyle.Bold));
            hdrTitle.Location = new Point(70, 12);
            var hdrSub = UITheme.CreateLabel("Scan QR & submit transaction details", UITheme.SubText, new Font("Segoe UI", 9));
            hdrSub.Location = new Point(72, 44);
            hdrPanel.Controls.AddRange(new Control[] { hdrIcon, hdrTitle, hdrSub });
            mainCard.Controls.Add(hdrPanel);

            int y = 85;

            // Booking Summary
            var summaryPanel = new Panel { Location = new Point(20, y), Width = 520, Height = 130, BackColor = Color.FromArgb(10, 28, 70) };
            UITheme.AddRoundedCornersToPanel(summaryPanel, 10);
            summaryPanel.Paint += (s, e) => UITheme.DrawGradientBackground(e, summaryPanel, Color.FromArgb(10, 28, 70), Color.FromArgb(5, 15, 45), 0f);

            var summaryTitle = UITheme.CreateLabel("📋 Booking Summary", UITheme.Yellow, new Font("Segoe UI", 10, FontStyle.Bold));
            summaryTitle.Location = new Point(15, 10);

            var colLeft = new Label
            {
                Text = $"🚗 Car:\n📅 Rental Days:\n💰 Price/Day:\n💵 Total Amount:",
                Font = new Font("Segoe UI", 10, FontStyle.Bold),
                ForeColor = UITheme.SubText,
                Location = new Point(15, 35),
                AutoSize = false,
                Width = 160,
                Height = 88,
                BackColor = Color.Transparent
            };
            var colRight = new Label
            {
                Text = $"{booking.CarName}\n{booking.RentalDays} days\n₹{booking.PricePerDay:N0}\n₹{booking.TotalAmount:N0}",
                Font = new Font("Segoe UI", 10, FontStyle.Bold),
                ForeColor = UITheme.White,
                Location = new Point(175, 35),
                AutoSize = false,
                Width = 330,
                Height = 88,
                BackColor = Color.Transparent
            };

            summaryPanel.Controls.AddRange(new Control[] { summaryTitle, colLeft, colRight });
            mainCard.Controls.Add(summaryPanel);
            y += 145;

            // QR Code Section
            var qrPanel = new Panel { Location = new Point(20, y), Width = 520, Height = 200, BackColor = Color.FromArgb(10, 28, 70) };
            UITheme.AddRoundedCornersToPanel(qrPanel, 10);
            qrPanel.Paint += (s, e) => UITheme.DrawGradientBackground(e, qrPanel, Color.FromArgb(10, 28, 70), Color.FromArgb(5, 15, 45), 0f);

            var qrTitle = UITheme.CreateLabel("📱 Scan QR Code to Pay", UITheme.Yellow, new Font("Segoe UI", 10, FontStyle.Bold));
            qrTitle.Location = new Point(15, 10);

            pbQr = new PictureBox
            {
                Location = new Point(30, 35),
                Width = 150,
                Height = 150,
                SizeMode = PictureBoxSizeMode.Zoom,
                BackColor = Color.White,
                BorderStyle = BorderStyle.FixedSingle
            };

            var qrInfoPanel = new Panel { Location = new Point(200, 35), Width = 300, Height = 155, BackColor = Color.Transparent };
            var upiLabel = new Label
            {
                Text = "UPI ID: 7248726111@ibl",
                Font = new Font("Segoe UI", 11, FontStyle.Bold),
                ForeColor = UITheme.Yellow,
                AutoSize = true,
                BackColor = Color.Transparent,
                Location = new Point(0, 10)
            };
            var qrInfoText = new Label
            {
                Text = "Scan this QR using UPI apps:\n• PhonePe\n• Google Pay\n• Paytm\n• BHIM UPI",
                Font = new Font("Segoe UI", 10),
                ForeColor = UITheme.White,
                AutoSize = true,
                BackColor = Color.Transparent,
                Location = new Point(0, 38)
            };
            var qrNote = new Label
            {
                Text = "⚠️ Admin will update QR code",
                Font = new Font("Segoe UI", 8),
                ForeColor = UITheme.ErrorRed,
                AutoSize = true,
                BackColor = Color.Transparent,
                Location = new Point(0, 130)
            };
            qrInfoPanel.Controls.AddRange(new Control[] { upiLabel, qrInfoText, qrNote });

            qrPanel.Controls.AddRange(new Control[] { qrTitle, pbQr, qrInfoPanel });
            mainCard.Controls.Add(qrPanel);
            y += 215;

            // Transaction ID
            AddFieldLabel(mainCard, "🔖 Enter Transaction ID (UTR Number)", y); y += 25;
            txtTransactionId = new TextBox
            {
                Location = new Point(20, y),
                Width = 520,
                Height = 42,
                BackColor = UITheme.InputBg,
                ForeColor = UITheme.White,
                Font = new Font("Segoe UI", 11),
                BorderStyle = BorderStyle.FixedSingle
            };
            mainCard.Controls.Add(txtTransactionId);
            y += 55;

            // Screenshot Upload
            AddFieldLabel(mainCard, "📸 Upload Payment Screenshot (Optional)", y); y += 25;
            var uploadPanel = new Panel { Location = new Point(20, y), Width = 520, Height = 42, BackColor = Color.FromArgb(15, 40, 100) };
            UITheme.AddRoundedCornersToPanel(uploadPanel, 6);

            lblScreenshotPath = UITheme.CreateLabel("No file selected", UITheme.SubText, new Font("Segoe UI", 9));
            lblScreenshotPath.Location = new Point(10, 12);
            lblScreenshotPath.Width = 380;

            var btnUpload = UITheme.CreateSecondaryButton("📂 Browse", 110, 36);
            btnUpload.Location = new Point(400, 3);
            btnUpload.Click += BtnUpload_Click;

            uploadPanel.Controls.AddRange(new Control[] { lblScreenshotPath, btnUpload });
            mainCard.Controls.Add(uploadPanel);
            y += 60;

            // Submit Button
            var btnConfirm = UITheme.CreatePrimaryButton("✅ I Have Completed Payment", 520, 52);
            btnConfirm.Location = new Point(20, y);
            btnConfirm.Font = new Font("Segoe UI", 12, FontStyle.Bold);
            btnConfirm.BackColor = UITheme.SuccessGreen;
            btnConfirm.FlatAppearance.MouseOverBackColor = Color.FromArgb(30, 130, 55);
            btnConfirm.ForeColor = UITheme.White;
            btnConfirm.Click += BtnConfirm_Click;
            mainCard.Controls.Add(btnConfirm);

            scroll.Controls.Add(mainCard);
            this.Controls.Add(scroll);
        }

        private void AddFieldLabel(Panel parent, string text, int y)
        {
            var lbl = UITheme.CreateLabel(text, UITheme.SubText, new Font("Segoe UI", 9, FontStyle.Bold));
            lbl.Location = new Point(20, y);
            parent.Controls.Add(lbl);
        }

        private void GenerateQRCode()
        {
            try
            {
                string upiData = $"upi://pay?pa=7248726111@ibl&pn=CarRentIndia&am={booking.TotalAmount}&cu=INR&tn=Booking{booking.Id}";
                using var qrGenerator = new QRCodeGenerator();
                using var qrData = qrGenerator.CreateQrCode(upiData, QRCodeGenerator.ECCLevel.Q);
                using var qrCode = new QRCode(qrData);
                var qrBitmap = qrCode.GetGraphic(8, Color.Black, Color.White, true);
                pbQr.Image = qrBitmap;
            }
            catch
            {
                // Fallback: draw a placeholder
                var bmp = new Bitmap(150, 150);
                using var g = Graphics.FromImage(bmp);
                g.Clear(Color.White);
                g.DrawString("QR CODE\n\nScan with\nUPI App", new Font("Segoe UI", 11, FontStyle.Bold), Brushes.Navy, new RectangleF(10, 20, 130, 120));
                pbQr.Image = bmp;
            }
        }

        private void BtnUpload_Click(object? sender, EventArgs e)
        {
            using var ofd = new OpenFileDialog
            {
                Title = "Select Payment Screenshot",
                Filter = "Image files (*.png;*.jpg;*.jpeg)|*.png;*.jpg;*.jpeg|All files (*.*)|*.*"
            };
            if (ofd.ShowDialog() == DialogResult.OK)
            {
                screenshotPath = ofd.FileName;
                string filename = Path.GetFileName(screenshotPath);
                lblScreenshotPath.Text = filename.Length > 35 ? filename.Substring(0, 32) + "..." : filename;
                lblScreenshotPath.ForeColor = UITheme.SuccessGreen;
            }
        }

        private void BtnConfirm_Click(object? sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtTransactionId.Text))
            {
                MessageBox.Show("Please enter the Transaction ID (UTR Number).",
                    "Required", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            // Update booking
            booking.TransactionId = txtTransactionId.Text.Trim();
            booking.PaymentStatus = "Paid";
            booking.PaymentScreenshotPath = screenshotPath;

            var savedBooking = DataHelper.Data.Bookings.Find(b => b.Id == booking.Id);
            if (savedBooking != null)
            {
                savedBooking.TransactionId = booking.TransactionId;
                savedBooking.PaymentStatus = "Paid";
                savedBooking.PaymentScreenshotPath = screenshotPath;
            }
            DataHelper.Save();

            // Success dialog
            var successForm = new Form
            {
                Size = new Size(480, 320),
                StartPosition = FormStartPosition.CenterParent,
                FormBorderStyle = FormBorderStyle.FixedDialog,
                BackColor = UITheme.CardBg,
                MaximizeBox = false,
                MinimizeBox = false,
                Text = "Payment Submitted"
            };
            successForm.Paint += (s2, e2) =>
            {
                UITheme.DrawGradientBackground(e2, successForm, UITheme.CardBg, UITheme.MidBlue, 135f);
                using var pen = new Pen(UITheme.SuccessGreen, 3);
                e2.Graphics.DrawRectangle(pen, 3, 3, successForm.Width - 7, successForm.Height - 7);
            };

            var checkLabel = new Label { Text = "✅", Font = new Font("Segoe UI Emoji", 48), AutoSize = true, BackColor = Color.Transparent, Location = new Point(190, 20) };
            var msgLabel = new Label
            {
                Text = "Payment Submitted Successfully!",
                Font = new Font("Segoe UI", 15, FontStyle.Bold),
                ForeColor = UITheme.SuccessGreen,
                AutoSize = true,
                BackColor = Color.Transparent,
                Location = new Point(60, 110)
            };
            var detailLabel = new Label
            {
                Text = $"Booking ID: #{booking.Id}\nAdmin will verify your payment shortly.",
                Font = new Font("Segoe UI", 10),
                ForeColor = UITheme.SubText,
                AutoSize = true,
                BackColor = Color.Transparent,
                Location = new Point(120, 155)
            };
            var closeBtn = UITheme.CreatePrimaryButton("✅ Done", 200, 44);
            closeBtn.Location = new Point(140, 225);
            closeBtn.Click += (s2, e2) => { successForm.Close(); };
            successForm.Controls.AddRange(new Control[] { checkLabel, msgLabel, detailLabel, closeBtn });
            successForm.ShowDialog(this);

            this.DialogResult = DialogResult.OK;
            this.Close();
        }
    }
}

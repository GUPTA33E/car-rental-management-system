using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;
using CarRentalManagementSystem.Helpers;
using CarRentalManagementSystem.Models;

namespace CarRentalManagementSystem.Forms
{
    public class AddCarForm : Form
    {
        private TextBox txtName = null!, txtBrand = null!, txtColor = null!, txtDescription = null!;
        private ComboBox cmbFuel = null!, cmbSeats = null!;
        private NumericUpDown numPrice = null!, numYear = null!;
        private CheckBox chkAvailable = null!;
        private Label lblError = null!;
        private Car? editCar;
        private bool isEditing = false;

        public AddCarForm(Car? car = null)
        {
            editCar = car;
            isEditing = car != null;
            InitializeComponent();
            BuildUI();
            if (isEditing) PopulateFields();
        }

        private void InitializeComponent()
        {
            this.Text = isEditing ? "Edit Car - Admin" : "Add New Car - Admin";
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
            };

            var card = new Panel
            {
                Width = 500,
                Height = 620,
                BackColor = UITheme.CardBg,
                Location = new Point(30, 25)
            };
            UITheme.AddRoundedCornersToPanel(card, 16);
            card.Paint += (s, e) =>
            {
                UITheme.DrawGradientBackground(e, card, UITheme.CardBg, UITheme.MidBlue, 160f);
                using var pen = new Pen(isEditing ? UITheme.AccentBlue : UITheme.SuccessGreen, 3);
                e.Graphics.DrawLine(pen, 0, 0, card.Width, 0);
            };

            // Header
            var headerIcon = new Label { Text = isEditing ? "✏️" : "➕", Font = new Font("Segoe UI Emoji", 28), AutoSize = true, BackColor = Color.Transparent, Location = new Point(200, 18) };
            var titleLbl = UITheme.CreateLabel(isEditing ? "Edit Car" : "Add New Car", UITheme.White, new Font("Segoe UI", 20, FontStyle.Bold));
            titleLbl.Location = new Point(150, 78);
            var subLbl = UITheme.CreateLabel(isEditing ? $"Editing: {editCar?.Name}" : "Add a new car to the fleet", UITheme.SubText, new Font("Segoe UI", 9));
            subLbl.Location = new Point(140, 110);
            card.Controls.AddRange(new Control[] { headerIcon, titleLbl, subLbl });

            int y = 140;

            // Car Name
            AddFieldLabel(card, "🚗 Car Name", y); y += 24;
            txtName = CreateTextBox(card, y, 440); y += 52;

            // Brand
            AddFieldLabel(card, "🏷️ Brand", y); y += 24;
            txtBrand = CreateTextBox(card, y, 440); y += 52;

            // Fuel Type & Seats (side by side)
            AddFieldLabel(card, "⛽ Fuel Type", y);
            var lblSeats = UITheme.CreateLabel("👥 Seating Capacity", UITheme.SubText, new Font("Segoe UI", 9, FontStyle.Bold));
            lblSeats.Location = new Point(260, y);
            card.Controls.Add(lblSeats);
            y += 24;

            cmbFuel = new ComboBox
            {
                Location = new Point(20, y),
                Width = 210,
                BackColor = UITheme.InputBg,
                ForeColor = UITheme.White,
                Font = new Font("Segoe UI", 11),
                FlatStyle = FlatStyle.Flat,
                DropDownStyle = ComboBoxStyle.DropDownList
            };
            cmbFuel.Items.AddRange(new object[] { "Petrol", "Diesel", "CNG", "Electric", "Hybrid" });
            cmbFuel.SelectedIndex = 0;
            card.Controls.Add(cmbFuel);

            cmbSeats = new ComboBox
            {
                Location = new Point(260, y),
                Width = 200,
                BackColor = UITheme.InputBg,
                ForeColor = UITheme.White,
                Font = new Font("Segoe UI", 11),
                FlatStyle = FlatStyle.Flat,
                DropDownStyle = ComboBoxStyle.DropDownList
            };
            cmbSeats.Items.AddRange(new object[] { "2", "4", "5", "6", "7", "8", "9" });
            cmbSeats.SelectedIndex = 2;
            card.Controls.Add(cmbSeats);
            y += 52;

            // Price & Year (side by side)
            AddFieldLabel(card, "💰 Price per Day (₹)", y);
            var lblYear = UITheme.CreateLabel("📅 Year", UITheme.SubText, new Font("Segoe UI", 9, FontStyle.Bold));
            lblYear.Location = new Point(260, y);
            card.Controls.Add(lblYear);
            y += 24;

            numPrice = new NumericUpDown
            {
                Location = new Point(20, y),
                Width = 210,
                Height = 42,
                Minimum = 100,
                Maximum = 100000,
                Value = 2000,
                Increment = 100,
                BackColor = UITheme.InputBg,
                ForeColor = UITheme.White,
                Font = new Font("Segoe UI", 11),
                BorderStyle = BorderStyle.FixedSingle
            };
            card.Controls.Add(numPrice);

            numYear = new NumericUpDown
            {
                Location = new Point(260, y),
                Width = 200,
                Height = 42,
                Minimum = 2010,
                Maximum = 2026,
                Value = 2023,
                BackColor = UITheme.InputBg,
                ForeColor = UITheme.White,
                Font = new Font("Segoe UI", 11),
                BorderStyle = BorderStyle.FixedSingle
            };
            card.Controls.Add(numYear);
            y += 52;

            // Color
            AddFieldLabel(card, "🎨 Color", y); y += 24;
            txtColor = CreateTextBox(card, y, 440); y += 52;

            // Description
            AddFieldLabel(card, "📝 Description", y); y += 24;
            txtDescription = new TextBox
            {
                Location = new Point(20, y),
                Width = 440,
                Height = 60,
                BackColor = UITheme.InputBg,
                ForeColor = UITheme.White,
                Font = new Font("Segoe UI", 10),
                BorderStyle = BorderStyle.FixedSingle,
                Multiline = true
            };
            card.Controls.Add(txtDescription);
            y += 72;

            // Availability
            chkAvailable = new CheckBox
            {
                Text = "✅ Available for Rent",
                Location = new Point(20, y),
                AutoSize = true,
                ForeColor = UITheme.White,
                Font = new Font("Segoe UI", 10),
                BackColor = Color.Transparent,
                Checked = true,
                Cursor = Cursors.Hand
            };
            card.Controls.Add(chkAvailable);
            y += 35;

            // Error label
            lblError = new Label { Text = "", Font = new Font("Segoe UI", 9, FontStyle.Bold), ForeColor = UITheme.ErrorRed, AutoSize = false, Width = 440, Height = 22, Location = new Point(20, y), BackColor = Color.Transparent, TextAlign = ContentAlignment.MiddleCenter };
            card.Controls.Add(lblError);
            y += 28;

            // Save button
            var btnSave = isEditing
                ? UITheme.CreateSecondaryButton("✏️ Update Car", 440, 48)
                : UITheme.CreateSuccessButton("➕ Add Car", 440, 48);
            btnSave.Location = new Point(20, y);
            btnSave.Font = new Font("Segoe UI", 12, FontStyle.Bold);
            btnSave.Click += BtnSave_Click;
            card.Controls.Add(btnSave);

            this.Controls.Add(card);
        }

        private TextBox CreateTextBox(Panel parent, int y, int width)
        {
            var tb = new TextBox
            {
                Location = new Point(20, y),
                Width = width,
                Height = 42,
                BackColor = UITheme.InputBg,
                ForeColor = UITheme.White,
                Font = new Font("Segoe UI", 11),
                BorderStyle = BorderStyle.FixedSingle
            };
            parent.Controls.Add(tb);
            return tb;
        }

        private void AddFieldLabel(Panel parent, string text, int y)
        {
            var lbl = UITheme.CreateLabel(text, UITheme.SubText, new Font("Segoe UI", 9, FontStyle.Bold));
            lbl.Location = new Point(20, y);
            parent.Controls.Add(lbl);
        }

        private void PopulateFields()
        {
            if (editCar == null) return;
            txtName.Text = editCar.Name;
            txtBrand.Text = editCar.Brand;
            txtColor.Text = editCar.Color;
            txtDescription.Text = editCar.Description;

            var fuelIdx = cmbFuel.Items.IndexOf(editCar.FuelType);
            cmbFuel.SelectedIndex = fuelIdx >= 0 ? fuelIdx : 0;

            var seatsIdx = cmbSeats.Items.IndexOf(editCar.SeatingCapacity.ToString());
            cmbSeats.SelectedIndex = seatsIdx >= 0 ? seatsIdx : 2;

            numPrice.Value = editCar.PricePerDay;
            numYear.Value = editCar.Year;
            chkAvailable.Checked = editCar.IsAvailable;
        }

        private void BtnSave_Click(object? sender, EventArgs e)
        {
            string name = txtName.Text.Trim();
            string brand = txtBrand.Text.Trim();
            string color = txtColor.Text.Trim();

            if (string.IsNullOrEmpty(name) || string.IsNullOrEmpty(brand))
            {
                lblError.Text = "⚠️ Car name and brand are required!";
                return;
            }

            if (isEditing && editCar != null)
            {
                editCar.Name = name;
                editCar.Brand = brand;
                editCar.FuelType = cmbFuel.SelectedItem?.ToString() ?? "Petrol";
                editCar.SeatingCapacity = int.Parse(cmbSeats.SelectedItem?.ToString() ?? "5");
                editCar.PricePerDay = numPrice.Value;
                editCar.Year = (int)numYear.Value;
                editCar.Color = color;
                editCar.Description = txtDescription.Text.Trim();
                editCar.IsAvailable = chkAvailable.Checked;
                DataHelper.Save();
                MessageBox.Show($"✅ '{name}' updated successfully!", "Updated", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            else
            {
                var newCar = new Car
                {
                    Id = DataHelper.GetNextCarId(),
                    Name = name,
                    Brand = brand,
                    FuelType = cmbFuel.SelectedItem?.ToString() ?? "Petrol",
                    SeatingCapacity = int.Parse(cmbSeats.SelectedItem?.ToString() ?? "5"),
                    PricePerDay = numPrice.Value,
                    Year = (int)numYear.Value,
                    Color = color,
                    Description = txtDescription.Text.Trim(),
                    IsAvailable = chkAvailable.Checked
                };
                DataHelper.Data.Cars.Add(newCar);
                DataHelper.Save();
                MessageBox.Show($"✅ '{name}' added to the fleet!", "Added", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }

            this.DialogResult = DialogResult.OK;
            this.Close();
        }
    }
}

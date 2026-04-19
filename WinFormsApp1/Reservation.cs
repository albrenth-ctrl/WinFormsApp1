using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text.Json;
using System.Windows.Forms;

namespace WinFormsApp1
{
    public partial class Reservation : Form
    {
        // Shared source of truth (all forms start from this)
        public static List<ReservationData> AllReservations = new List<ReservationData>();

        private readonly string filePath = Path.Combine(Application.StartupPath, "reservation_data.json");
        private System.Windows.Forms.Timer autoSaveTimer;
        private bool atTop = true;

        public static class SharedData
        {
            public static Reservation? ReservationForm { get; set; } = null;
            public static History? HistoryForm { get; set; } = null;
            public static Admin? AdminForm { get; set; } = null;
            public static Statistics? StatisticsForm { get; set; } = null;
        }

        public Reservation()
        {
            try
            {
                InitializeComponent();
                StartPosition = FormStartPosition.CenterScreen;
                this.TopLevel = false;
                this.FormBorderStyle = FormBorderStyle.None;
                this.Dock = DockStyle.Fill;

                SetupReservationsDataGridView();
                LoadAllReservations();   // Load into AllReservations
                LoadUserReservations();  // Show only user‑side view

                textBox3.KeyPress += textBox3_KeyPress;

                dateTimePicker1.Format = DateTimePickerFormat.Custom;
                dateTimePicker1.CustomFormat = "MM/dd/yyyy hh:mm tt";
                dateTimePicker1.ShowUpDown = true;

                autoSaveTimer = new System.Windows.Forms.Timer();
                autoSaveTimer.Interval = 5000;
                autoSaveTimer.Tick += (s, e) => SaveAllReservations();
                autoSaveTimer.Start();

                SharedData.ReservationForm = this;
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    $"Failed to initialize Reservation form.\n\nDetails: {ex.Message}",
                    "Initialization Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error
                );
                throw;
            }
        }

        protected override void OnFormClosing(FormClosingEventArgs e)
        {
            SaveAllReservations();
            autoSaveTimer?.Stop();
            SharedData.ReservationForm = null;
            base.OnFormClosing(e);
        }

        // Save: AllReservations (global source of truth)
        private void SaveAllReservations()
        {
            try
            {
                var json = JsonSerializer.Serialize(AllReservations, new JsonSerializerOptions
                {
                    WriteIndented = true
                });
                File.WriteAllText(filePath, json);
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"Save error: {ex.Message}");
            }
        }

        // Load: AllReservations (global source of truth)
        private void LoadAllReservations()
        {
            try
            {
                if (!File.Exists(filePath)) return;

                string json = File.ReadAllText(filePath);
                AllReservations = JsonSerializer.Deserialize<List<ReservationData>>(json)
                    ?? new List<ReservationData>();
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    $"Failed to load saved data: {ex.Message}\nStarting fresh.",
                    "Load Warning",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning
                );
                AllReservations = new List<ReservationData>();
            }
        }

        private void textBox3_KeyPress(object? sender, KeyPressEventArgs e)
        {
            try
            {
                if (!char.IsControl(e.KeyChar) && !char.IsDigit(e.KeyChar))
                {
                    e.Handled = true;
                    MessageBox.Show("Only numbers are allowed!", "Input Error",
                        MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }
                if (!char.IsControl(e.KeyChar) && textBox3.Text.Length >= 11)
                {
                    e.Handled = true;
                    MessageBox.Show("Maximum 11 digits allowed!", "Input Error",
                        MessageBoxButtons.OK, MessageBoxIcon.Warning);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    $"Input validation error.\n\nDetails: {ex.Message}",
                    "Input Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error
                );
            }
        }

        public class ReservationData
        {
            public string Name { get; set; } = "";
            public string Contact { get; set; } = "";
            public string Pitch { get; set; } = "";
            public string Players { get; set; } = "";
            public string DateTime { get; set; } = "";
            public string Hours { get; set; } = "";
            public string Price { get; set; } = "";
        }

        private void SetupReservationsDataGridView()
        {
            try
            {
                dataGridView1.Columns.Clear();
                dataGridView1.Columns.Add("Name", "Name");
                dataGridView1.Columns.Add("Contact", "Contact Number");
                dataGridView1.Columns.Add("Pitch", "Pitch");
                dataGridView1.Columns.Add("Players", "Players");
                dataGridView1.Columns.Add("DateTime", "Date & Time");
                dataGridView1.Columns.Add("Hours", "Hours");
                dataGridView1.Columns.Add("Price", "Total Price");

                dataGridView1.ReadOnly = true;
                dataGridView1.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
                dataGridView1.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    $"Failed to set up the reservations table.\n\nDetails: {ex.Message}",
                    "Setup Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error
                );
            }
        }

        private void LoadUserReservations()
        {
            dataGridView1.Rows.Clear();

            // ✅ New at the top: newest item (index 0) is shown first
            for (int i = 0; i < AllReservations.Count; i++)
            {
                var r = AllReservations[i];
                InsertReservationRow(r.Name, r.Contact, r.Pitch, r.Players,
                                    r.DateTime, r.Hours, r.Price);
            }
        }

        private void InsertReservationRow(string name, string contact, string pitch,
                                          string players, string dateTime,
                                          string hours, string price)
        {
            try
            {
                string cleanHours = (hours ?? "").Replace(" hours", "").Trim();
                string hoursDisplay = cleanHours + " hours";

                if (atTop)
                    dataGridView1.Rows.Insert(0,
                        name ?? "",
                        contact ?? "",
                        pitch ?? "",
                        players ?? "",
                        dateTime ?? "",
                        hoursDisplay,
                        price ?? "");
                else
                    dataGridView1.Rows.Add(
                        name ?? "",
                        contact ?? "",
                        pitch ?? "",
                        players ?? "",
                        dateTime ?? "",
                        hoursDisplay,
                        price ?? "");
            }
            catch { /* silently ignore */ }
        }

        private void comboBox3_SelectedIndexChanged(object sender, EventArgs e)
        {
            try
            {
                if (comboBox3.SelectedIndex == -1)
                {
                    textBox1.Text = "";
                    return;
                }
                int hoursSelected = comboBox3.SelectedIndex + 1;
                textBox1.Text = "₱" + (150 * hoursSelected);
                textBox1.ReadOnly = true;
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    $"Failed to update price.\n\nDetails: {ex.Message}",
                    "Price Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error
                );
            }
        }

        private void AddReservation(ReservationData entry)
        {
            AllReservations.Insert(0, entry);

            if (SharedData.HistoryForm != null)
                SharedData.HistoryForm.AddReservation(entry);

            if (SharedData.AdminForm != null)
                SharedData.AdminForm.AddReservation(entry);

            if (SharedData.StatisticsForm != null)
                SharedData.StatisticsForm.AddReservation(entry);
        }

        // Delete from global list → auto reflects in all forms on next reload
        private void DeleteReservation(string name, string pitch, string dateTime)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(name) ||
                    string.IsNullOrWhiteSpace(pitch) ||
                    string.IsNullOrWhiteSpace(dateTime)) return;

                AllReservations.RemoveAll(r =>
                    r.Name == name &&
                    r.Pitch == pitch &&
                    r.DateTime == dateTime);
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    $"Failed to delete reservation.\n\nDetails: {ex.Message}",
                    "Delete Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error
                );
            }
        }

        // Main reservation button
        private void button2_Click(object sender, EventArgs e)
        {
          
            
        }

        // Delete button (only deletes from global list)
        private void button1_Click(object sender, EventArgs e)
        {
           
        }

        private void button1_Click_1(object sender, EventArgs e)
        {
            try
            {
                if (dataGridView1.SelectedRows.Count == 0)
                {
                    MessageBox.Show("Please select a reservation to delete.", "No Selection",
                        MessageBoxButtons.OK, MessageBoxIcon.Hand);
                    return;
                }

                var row = dataGridView1.SelectedRows[0];
                var result = MessageBox.Show("Are you sure you want to delete this reservation?",
                    "Delete Confirmation", MessageBoxButtons.YesNo, MessageBoxIcon.Warning);

                if (result == DialogResult.Yes)
                {
                    dataGridView1.Rows.Remove(row);
                    // ✅ No deletion from AllReservations
                    // ✅ No SaveAllReservations() if you don’t want this row to be gone globally

                    MessageBox.Show("Reservation deleted locally only.\n" +
                                    "Other forms are not affected.",
                                    "Deleted",
                                    MessageBoxButtons.OK,
                                    MessageBoxIcon.Information);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    $"Delete error: {ex.Message}",
                    "Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }

        private void button2_Click_1(object sender, EventArgs e)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(textBox2.Text))
                {
                    MessageBox.Show("Please enter your Name.", "Incomplete Form",
                        MessageBoxButtons.OK, MessageBoxIcon.Hand);
                    return;
                }
                if (comboBox1.SelectedIndex == -1)
                {
                    MessageBox.Show("Please select a Pitch.", "Incomplete Form",
                        MessageBoxButtons.OK, MessageBoxIcon.Hand);
                    return;
                }
                if (comboBox2.SelectedIndex == -1)
                {
                    MessageBox.Show("Please select Players.", "Incomplete Form",
                        MessageBoxButtons.OK, MessageBoxIcon.Hand);
                    return;
                }
                if (comboBox3.SelectedIndex == -1)
                {
                    MessageBox.Show("Please select Hours.", "Incomplete Form",
                        MessageBoxButtons.OK, MessageBoxIcon.Hand);
                    return;
                }

                int hoursSelected = comboBox3.SelectedIndex + 1;
                var entry = new ReservationData
                {
                    Name = textBox2.Text.Trim(),
                    Contact = string.IsNullOrWhiteSpace(textBox3.Text)
                        ? "N/A"
                        : textBox3.Text.Trim(),
                    Pitch = comboBox1.Text,
                    Players = comboBox2.Text,
                    DateTime = dateTimePicker1.Value.ToString("MM/dd/yyyy hh:mm tt"),
                    Hours = hoursSelected.ToString(),
                    Price = "₱" + (150 * hoursSelected)
                };

                AddReservation(entry);
                InsertReservationRow(entry.Name, entry.Contact, entry.Pitch, entry.Players,
                    entry.DateTime, entry.Hours, entry.Price);
                SaveAllReservations();

                MessageBox.Show(
                    $"===== RESERVATION RECEIPT =====\n" +
                    $"Name       : {entry.Name}\n" +
                    $"Contact    : {entry.Contact}\n" +
                    $"Pitch      : {entry.Pitch}\n" +
                    $"Players    : {entry.Players}\n" +
                    $"Date & Time: {entry.DateTime}\n" +
                    $"Hours      : {entry.Hours} hours\n" +
                    $"Total Price: {entry.Price}\n" +
                    "================================",
                    "Reservation Confirmed",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information
                );
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    $"Reservation error: {ex.Message}",
                    "Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }

        private void comboBox3_SelectedIndexChanged_1(object sender, EventArgs e)
        {
            try
            {
                if (comboBox3.SelectedIndex == -1)
                {
                    textBox1.Text = "";
                    return;
                }
                int hoursSelected = comboBox3.SelectedIndex + 1;
                textBox1.Text = "₱" + (150 * hoursSelected);
                textBox1.ReadOnly = true;
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    $"Failed to update price.\n\nDetails: {ex.Message}",
                    "Price Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error
                );
            }
        }

        private void textBox3_TextChanged(object sender, EventArgs e)
        {

        }

        private void panel1_Paint(object sender, PaintEventArgs e)
        {

        }
    }
}


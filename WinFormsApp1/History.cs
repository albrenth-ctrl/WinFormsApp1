using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text.Json;
using System.Windows.Forms;
using static System.Net.WebRequestMethods;

namespace WinFormsApp1
{
    public partial class History : Form
    {
        private readonly Stack<Reservation.ReservationData> _deletedReservations = new();
        private List<Reservation.ReservationData> _loadedReservations = new();
        private bool atTop;

        // File is only for Reservation; History just reads from shared list
        private readonly string userReservationsFile = Path.Combine(Application.StartupPath, "reservation_data.json");
        public void ReloadReservations()
        {
            LoadAllReservations();
        }
        public History()
        {
            try
            {
                InitializeComponent();
                this.TopLevel = false;
                this.FormBorderStyle = FormBorderStyle.None;
                this.Dock = DockStyle.Fill;

                dateTimePicker1.Format = DateTimePickerFormat.Custom;
                dateTimePicker1.CustomFormat = "MM/dd/yyyy hh:mm tt";
                dateTimePicker1.ShowUpDown = true;

                textBox3.KeyPress += textBox3_KeyPress;
                SetupDataGridView();
                LoadAllReservations();
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    $"Failed to initialize History form.\n\nDetails: {ex.Message}",
                    "Initialization Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error
                );
                throw;
            }
        }

        private void SetupDataGridView()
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
                dataGridView1.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
                dataGridView1.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    $"Failed to set up the history table.\n\nDetails: {ex.Message}",
                    "Setup Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error
                );
                throw;
            }
        }

        protected override void OnFormClosing(FormClosingEventArgs e)
        {
            base.OnFormClosing(e);
        }

        public void RefreshData() => LoadAllReservations();

        // ✅ Only you see it in History; deletion is local to History
        private void LoadAllReservations()
        {
                    try
                    {
                        dataGridView1.Rows.Clear();
                        _loadedReservations.Clear();

                        // Read from shared global list (from Reservation)
                        foreach (var r in Reservation.AllReservations)
                        {
                            var clone = new Reservation.ReservationData
                            {
                                Name = r.Name,
                                Contact = r.Contact,
                                Pitch = r.Pitch,
                                Players = r.Players,
                                DateTime = r.DateTime,
                                Hours = r.Hours,
                                Price = r.Price
                            };

                            _loadedReservations.Insert(0, clone);
                            AddRowToGrid(clone);
                        }
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show(
                            $"Failed to load history records.\n\nDetails: {ex.Message}",
                            "Load Error",
                            MessageBoxButtons.OK,
                            MessageBoxIcon.Error
                        );
                    }
                }

        private void AddRowToGrid(Reservation.ReservationData r)
        {
            try
            {
                if (r == null)
                    throw new ArgumentNullException(nameof(r), "Reservation data cannot be null.");

                string cleanHours = (r.Hours ?? "").Replace(" hours", "").Trim();
                string hoursDisplay = cleanHours + " hours";

                if (atTop)
                    dataGridView1.Rows.Insert(0,
                        r.Name ?? "",
                        r.Contact ?? "",
                        r.Pitch ?? "",
                        r.Players ?? "",
                        r.DateTime ?? "",
                        hoursDisplay,
                        r.Price ?? "");
                else
                    dataGridView1.Rows.Add(
                        r.Name ?? "",
                        r.Contact ?? "",
                        r.Pitch ?? "",
                        r.Players ?? "",
                        r.DateTime ?? "",
                        hoursDisplay,
                        r.Price ?? "");
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    $"Failed to add row to history table.\n\nDetails: {ex.Message}",
                    "Row Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error
                );
                throw;
            }
        }

        // ✅ Called by Reservation when a new reservation is added (read‑only here)
        public void AddReservation(Reservation.ReservationData entry)
        {
            try
            {
                // Optional: avoid duplicate rows in History’s view
                bool duplicate = _loadedReservations.Any(r =>
                    r.Name.Equals(entry.Name, StringComparison.OrdinalIgnoreCase) &&
                    r.Pitch.Equals(entry.Pitch, StringComparison.OrdinalIgnoreCase) &&
                    r.DateTime.Equals(entry.DateTime, StringComparison.OrdinalIgnoreCase));

                if (duplicate) return;

                // Clone it so History owns its own copy
                var clone = new Reservation.ReservationData
                {
                    Name = entry.Name,
                    Contact = entry.Contact,
                    Pitch = entry.Pitch,
                    Players = entry.Players,
                    DateTime = entry.DateTime,
                    Hours = entry.Hours.Replace(" hours", "").Trim(),
                    Price = entry.Price
                };

                _loadedReservations.Insert(0, clone);
                AddRowToGrid(clone);
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    $"Failed to add reservation.\n\nDetails: {ex.Message}",
                    "Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }

        // Optional: overloads if Reservation is still calling the old string‑based method
        public void AddReservation(string name, string contact, string pitch,
                                   string players, string dateTime,
                                   string hours, string price)
        {

            var entry = new Reservation.ReservationData

            {
                Name = name,
                Contact = contact,
                Pitch = pitch,
                Players = players,
                DateTime = dateTime,
                Hours = hours.Replace(" hours", "").Trim(),
                Price = price
            };

            AddReservation(entry);
        }

        private void textBox3_KeyPress(object sender, KeyPressEventArgs e)
        {
            try
            {
                if (!char.IsDigit(e.KeyChar) && !char.IsControl(e.KeyChar))
                    e.Handled = true;

                if (!char.IsControl(e.KeyChar) && textBox3.Text.Length >= 11)
                    e.Handled = true;
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    $"Input validation error.\n\nDetails: {ex.Message}",
                    "Input Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
                throw;
            }
        }

        // Search (button1)
        private void button1_Click(object sender, EventArgs e)
        {
            try
            {
                string search = (textBox1.Text ?? "").ToLower().Trim();

                if (string.IsNullOrWhiteSpace(search))
                {
                    LoadAllReservations();
                    return;
                }

                dataGridView1.Rows.Clear();

                foreach (var r in _loadedReservations)
                {
                    if ((r.Name ?? "").ToLower().Contains(search) ||
                        (r.Contact ?? "").ToLower().Contains(search) ||
                        (r.Pitch ?? "").ToLower().Contains(search) ||
                        (r.Players ?? "").ToLower().Contains(search) ||
                        (r.DateTime ?? "").ToLower().Contains(search) ||
                        (r.Price ?? "").ToLower().Contains(search))
                    {
                        AddRowToGrid(r);
                    }
                }

                if (dataGridView1.Rows.Count == 0)
                {
                    MessageBox.Show("No results found matching your search.",
                                    "No Results",
                                    MessageBoxButtons.OK,
                                    MessageBoxIcon.Information);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    $"Search failed.\n\nDetails: {ex.Message}",
                    "Search Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
                throw;
            }
        }

        // Filter (checkBox1)
        private void checkBox1_CheckedChanged(object sender, EventArgs e)
        {
            try
            {
                if (!checkBox1.Checked)
                {
                    LoadAllReservations();
                    return;
                }

                string searchPitch = (comboBox1.Text ?? "").ToLower().Trim();
                string searchPlayers = (comboBox2.Text ?? "").ToLower().Trim();
                DateTime searchDate = dateTimePicker1.Value.Date;

                dataGridView1.Rows.Clear();

                foreach (var r in _loadedReservations)
                {
                    bool pitchMatch = string.IsNullOrWhiteSpace(searchPitch) ||
                                      (r.Pitch ?? "").ToLower().Contains(searchPitch);

                    bool playersMatch = string.IsNullOrWhiteSpace(searchPlayers) ||
                                        (r.Players ?? "").ToLower().Contains(searchPlayers);

                    if (string.IsNullOrWhiteSpace(r.DateTime) ||
                        !DateTime.TryParse(r.DateTime, out DateTime resDate))
                        continue;

                    bool dateMatch = resDate.Date == searchDate;

                    if (pitchMatch && playersMatch && dateMatch)
                        AddRowToGrid(r);
                }

                if (dataGridView1.Rows.Count == 0)
                {
                    MessageBox.Show("No reservations match the selected filters.",
                                    "No Results",
                                    MessageBoxButtons.OK,
                                    MessageBoxIcon.Information);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    $"Filter failed.\n\nDetails: {ex.Message}",
                    "Filter Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
                throw;
            }
        }

        // Delete (button3) – only deletes from History’s local list + UI
        private void button3_Click(object sender, EventArgs e)
        {
            try
            {
                if (dataGridView1.SelectedRows.Count == 0)
                {
                    MessageBox.Show("Please select a reservation to delete.",
                                    "No Selection",
                                    MessageBoxButtons.OK,
                                    MessageBoxIcon.Hand);
                    return;
                }

                var row = dataGridView1.SelectedRows[0];

                string name = row.Cells[0].Value?.ToString() ?? "";
                string pitch = row.Cells[2].Value?.ToString() ?? "";
                string dt = row.Cells[4].Value?.ToString() ?? "";

                var matchLocal = _loadedReservations.FirstOrDefault(r =>
                    r.Name == name && r.Pitch == pitch && r.DateTime == dt);

                if (matchLocal == null) return;

                // Save to undo stack
                _deletedReservations.Push(matchLocal);

                // Remove from local list only (not from Reservation.AllReservations)
                _loadedReservations.Remove(matchLocal);
                dataGridView1.Rows.Remove(row);
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    $"Delete failed.\n\n{ex.Message}",
                    "Delete Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }

        // Undo (button2)
        private void button2_Click(object sender, EventArgs e)
        {
            try
            {
                if (_deletedReservations.Count == 0)
                {
                    MessageBox.Show("Nothing to undo.",
                                    "Nothing to Undo",
                                    MessageBoxButtons.OK,
                                    MessageBoxIcon.Information);
                    return;
                }

                var last = _deletedReservations.Pop();
                _loadedReservations.Insert(0, last);
                AddRowToGrid(last);
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    $"Undo failed.\n\n{ex.Message}",
                    "Undo Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }

        private void panel2_Paint(object sender, PaintEventArgs e) { }
        private void panel3_Paint(object sender, PaintEventArgs e) { }

        private void comboBox1_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void comboBox2_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void textBox3_TextChanged(object sender, EventArgs e)
        {

        }

        private void textBox1_TextChanged(object sender, EventArgs e)
        {

        }
    }
}
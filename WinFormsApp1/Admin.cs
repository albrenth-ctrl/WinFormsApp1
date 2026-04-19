using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows.Forms;
using System.IO;
using System.Text.Json;

namespace WinFormsApp1
{
    public partial class Admin : Form
    {
        private readonly Stack<Reservation.ReservationData> _deletedReservations = new();
        private List<Reservation.ReservationData> _loadedReservations = new();

        // Admin can read from shared list; file is optional (if you want extra backup)
        private readonly string reservationsFile = Path.Combine(Application.StartupPath, "reservation_data.json");
        public void ReloadReservations()
        {
            LoadReservations();
        }
        public Admin()
        {
            try
            {
                InitializeComponent();
                StartPosition = FormStartPosition.CenterScreen;

                SetupDataGridView();
                LoadReservations();
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    $"Failed to initialize Admin form.\n\nDetails: {ex.Message}",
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
                dataGridadminView1.Columns.Clear();
                dataGridadminView1.Columns.Add("Name", "Name");
                dataGridadminView1.Columns.Add("Contact", "Contact Number");
                dataGridadminView1.Columns.Add("Pitch", "Pitch");
                dataGridadminView1.Columns.Add("Players", "Players");
                dataGridadminView1.Columns.Add("DateTime", "Date & Time");
                dataGridadminView1.Columns.Add("Hours", "Hours");
                dataGridadminView1.Columns.Add("Price", "Total Price");

                dataGridadminView1.ReadOnly = true;
                dataGridadminView1.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
                dataGridadminView1.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    $"Failed to set up the admin table.\n\nDetails: {ex.Message}",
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
            // Optional: save Admin’s own view (comment out if not needed)
            // SaveReservationsToFile();
        }

        // Optional: only if you want Admin to save its own JSON file
        private void SaveReservationsToFile()
        {
            try
            {
                // Save Admin’s own copy (if you still want it)
                string json = JsonSerializer.Serialize(_loadedReservations, new JsonSerializerOptions { WriteIndented = true });
                File.WriteAllText(reservationsFile, json);
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    $"Failed to save reservations.\n\nDetails: {ex.Message}",
                    "Save Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }

        // ✅ Only clears Admin’s grid/list; reads from shared global list
        private void LoadReservations()
        {
            try
            {
                dataGridadminView1.Rows.Clear();
                _loadedReservations.Clear();

                // Read from shared global list (from Reservation)
                foreach (var r in Reservation.AllReservations.AsEnumerable().Reverse())
                {
                    // Clone so Admin owns its own copy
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

                    _loadedReservations.Add(clone);
                    AddRowToGrid(clone);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    $"Failed to load reservations.\n\nDetails: {ex.Message}",
                    "Load Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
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

                dataGridadminView1.Rows.Insert(0,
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
                    $"Failed to insert row into admin table.\n\nDetails: {ex.Message}",
                    "Row Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
                throw;
            }
        }

        // ✅ Received from Reservation (only adds to Admin’s own list)
        public void AddReservation(Reservation.ReservationData entry)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(entry?.Name))
                    throw new ArgumentException("Name cannot be empty.", nameof(entry));
                if (string.IsNullOrWhiteSpace(entry.Pitch))
                    throw new ArgumentException("Pitch cannot be empty.", nameof(entry));
                if (string.IsNullOrWhiteSpace(entry.DateTime))
                    throw new ArgumentException("Date and time cannot be empty.", nameof(entry));

                // Avoid duplicate rows in Admin’s view
                bool duplicate = _loadedReservations.Any(r =>
                    (r.Name ?? "") == (entry.Name ?? "") &&
                    (r.Pitch ?? "") == (entry.Pitch ?? "") &&
                    (r.DateTime ?? "") == (entry.DateTime ?? ""));

                if (duplicate)
                {
                    MessageBox.Show("This reservation already exists in the Admin view.",
                                    "Duplicate Entry",
                                    MessageBoxButtons.OK,
                                    MessageBoxIcon.Warning);
                    return;
                }

                // Clone so Admin owns it
                var clone = new Reservation.ReservationData
                {
                    Name = entry.Name,
                    Contact = entry.Contact,
                    Pitch = entry.Pitch,
                    Players = entry.Players,
                    DateTime = entry.DateTime,
                    Hours = (entry.Hours ?? "").Replace(" hours", "").Trim(),
                    Price = entry.Price
                };

                _loadedReservations.Insert(0, clone);
                AddRowToGrid(clone);
            }
            catch (ArgumentException ex)
            {
                MessageBox.Show(
                    $"Invalid reservation data.\n\nDetails: {ex.Message}",
                    "Validation Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);
                throw;
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    $"Failed to add reservation to admin.\n\nDetails: {ex.Message}",
                    "Add Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
                throw;
            }
        }

        // Overload for old Reservation method (string‑based)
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

        // ✅ Delete only from Admin’s own list (no touch to Reservation.AllReservations)
        private void DeleteSelectedRow()
        {
            try
            {
                if (dataGridadminView1.SelectedRows.Count == 0)
                {
                    MessageBox.Show("Please select a reservation to delete.",
                                    "No Selection",
                                    MessageBoxButtons.OK,
                                    MessageBoxIcon.Warning);
                    return;
                }

                if (MessageBox.Show("Are you sure you want to delete this reservation?\n\n" +
                                    "Note: This only removes it from the Admin view.",
                                    "Confirm Delete",
                                    MessageBoxButtons.YesNo,
                                    MessageBoxIcon.Warning) != DialogResult.Yes)
                    return;

                var row = dataGridadminView1.SelectedRows[0];

                string name = row.Cells[0].Value?.ToString() ?? "";
                string pitch = row.Cells[2].Value?.ToString() ?? "";
                string dateTime = row.Cells[4].Value?.ToString() ?? "";

                var match = _loadedReservations.FirstOrDefault(r =>
                    (r.Name ?? "") == name &&
                    (r.Pitch ?? "") == pitch &&
                    (r.DateTime ?? "") == dateTime);

                if (match == null)
                    throw new InvalidOperationException("The selected reservation could not be found in the admin records.");

                // Save to undo stack
                _deletedReservations.Push(match);

                // Remove only from Admin’s own list
                _loadedReservations.Remove(match);
                dataGridadminView1.Rows.Remove(row);

                MessageBox.Show("Reservation removed from Admin view.\n" +
                                "Other forms are not affected.",
                                "Deleted",
                                MessageBoxButtons.OK,
                                MessageBoxIcon.Information);
            }
            catch (InvalidOperationException ex)
            {
                MessageBox.Show(
                    $"Delete operation failed.\n\nDetails: {ex.Message}",
                    "Delete Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);
                throw;
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    $"An unexpected error occurred while deleting.\n\nDetails: {ex.Message}",
                    "Delete Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
                throw;
            }
        }

        // Undo Delete (button1) — restores only in Admin view
        private void button1_Click(object sender, EventArgs e)
        {
            try
            {
                if (_deletedReservations.Count == 0)
                {
                    MessageBox.Show("There is nothing to undo.",
                                    "Undo",
                                    MessageBoxButtons.OK,
                                    MessageBoxIcon.Information);
                    return;
                }

                var last = _deletedReservations.Pop();

                if (last == null)
                    throw new InvalidOperationException("Restored reservation data is invalid.");

                _loadedReservations.Insert(0, last);
                AddRowToGrid(last);

                MessageBox.Show("Last deleted reservation has been restored in Admin view.",
                                "Undo Successful",
                                MessageBoxButtons.OK,
                                MessageBoxIcon.Information);
            }
            catch (InvalidOperationException ex)
            {
                MessageBox.Show(
                    $"Undo failed.\n\nDetails: {ex.Message}",
                    "Undo Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);
                throw;
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    $"An unexpected error occurred during undo.\n\nDetails: {ex.Message}",
                    "Undo Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
                throw;
            }
        }

        // Delete button (button2)
        private void button2_Click(object sender, EventArgs e)
        {
            try
            {
                DeleteSelectedRow();
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    $"Delete action failed.\n\nDetails: {ex.Message}",
                    "Delete Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
                throw;
            }
        }

        // Empty handlers
        private void textBox3_TextChanged(object sender, EventArgs e) { }
        private void panel1_Paint(object sender, PaintEventArgs e) { }
        private void Admin_Load(object sender, EventArgs e) { }
        private void dataGridadminView1_CellContentClick(object sender, DataGridViewCellEventArgs e) { }
        private void label1_Click(object sender, EventArgs e) { }
        private void vScrollBar1_Scroll(object sender, ScrollEventArgs e) { }
    }
}
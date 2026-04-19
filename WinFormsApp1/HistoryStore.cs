using System;
using System.Collections.Generic;
using System.IO;
using System.Text.Json;
using System.Windows.Forms;

namespace WinFormsApp1
{
    public static class HistoryStore
    {
        public static event Action? HistoryChanged;

        private static readonly string historyFile = Path.Combine(
            Application.StartupPath, "history.json");

        public static void AddHistory(string name, string pitch, string contact,
            string players, DateTime dateTime)
        {

             MessageBox.Show("AddHistory called! Saving to: " + historyFile);
            var entry = new Reservation.ReservationData
            {
                Name = name,
                Pitch = pitch,
                Contact = contact,
                Players = players,
                DateTime = dateTime.ToString("MM/dd/yyyy hh:mm tt"),
                Hours = "1",
                Price = "₱150"
            };

            List<Reservation.ReservationData> history = File.Exists(historyFile)
                ? JsonSerializer.Deserialize<List<Reservation.ReservationData>>(
                    File.ReadAllText(historyFile))
                  ?? new List<Reservation.ReservationData>()
                : new List<Reservation.ReservationData>();

            history.Insert(0, entry);
            File.WriteAllText(historyFile, JsonSerializer.Serialize(history,
                new JsonSerializerOptions { WriteIndented = true }));

            // Fire event to notify all subscribers
            HistoryChanged?.Invoke();
        }
        public static string GetHistoryFilePath() => historyFile;
        public static List<Reservation.ReservationData> GetHistory()
        {
            if (!File.Exists(historyFile)) return new List<Reservation.ReservationData>();
            return JsonSerializer.Deserialize<List<Reservation.ReservationData>>(
                       File.ReadAllText(historyFile))
                   ?? new List<Reservation.ReservationData>();
        }
    }
}
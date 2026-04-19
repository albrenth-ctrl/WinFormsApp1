using System;

namespace WinFormsApp1
{
    public partial class History
    {
        public void ReloadReservations()
        {
            try
            {
                // Re-load the internal reservations source and refresh the UI
                LoadAllReservations();
                RefreshData();
            }
            catch (Exception ex)
            {
                System.Windows.Forms.MessageBox.Show(
                    $"Failed to reload reservations: {ex.Message}",
                    "Reload Error",
                    System.Windows.Forms.MessageBoxButtons.OK,
                    System.Windows.Forms.MessageBoxIcon.Error
                );
            }
        }
    }
}
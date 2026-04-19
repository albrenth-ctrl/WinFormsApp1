using System;
using System.Collections.Generic;
using System.Drawing;
using System.Globalization;
using System.Linq;
using System.Windows.Forms;
using ToolTip = System.Windows.Forms.ToolTip;

namespace WinFormsApp1
{
    public partial class Statistics : Form
    {
        private readonly string[] _days = { "Mon", "Tue", "Wed", "Thu", "Fri", "Sat", "Sun" };
        private Dictionary<string, int> _weeklyData = new();
        private DateTime _lastWeekStart;

        private int _totalReservations = 0;
        private decimal _totalRevenue = 0;

        private string _hoveredDay = "";

        // Labels: total stats + date/time
        private Label lblTotalReservations;
        private Label lblTotalRevenue;
        private Label lblDateTime;
        private ToolTip toolTip1;

        // Timer for live date/time
        private System.Windows.Forms.Timer _dateTimeTimer;

        private static DateTime PhilippineNow =>
            TimeZoneInfo.ConvertTimeBySystemTimeZoneId(DateTime.UtcNow, "Singapore Standard Time");
        private static DateTime PhilippineToday => PhilippineNow.Date;

        public Statistics()
        {
            InitializeComponent();

            // ToolTip
            toolTip1 = new ToolTip();

            // Ensure labels exist
            CreateOrEnsureLabels();

            // Timer for live date/time
            _dateTimeTimer = new System.Windows.Forms.Timer { Interval = 1000 };
            _dateTimeTimer.Tick += (s, e) => UpdateDateTime();
        }

        private void CreateOrEnsureLabels()
        {
            // Total Reservations (black, bold, big)
            if (lblTotalReservations == null)
            {
                lblTotalReservations = new Label
                {
                    AutoSize = true,
                    ForeColor = Color.FromArgb(0, 0, 0),      // Black
                    BackColor = Color.Transparent,
                    Font = new Font("Segoe UI", 12f, FontStyle.Bold),
                    Text = "Total Reservations: 0"
                };
                Controls.Add(lblTotalReservations);
            }

            // Total Revenue (same style)
            if (lblTotalRevenue == null)
            {
                lblTotalRevenue = new Label
                {
                    AutoSize = true,
                    ForeColor = Color.FromArgb(0, 0, 0),
                    BackColor = Color.Transparent,
                    Font = new Font("Segoe UI", 12f, FontStyle.Bold),
                    Text = "Total Revenue: ₱0.00"
                };
                Controls.Add(lblTotalRevenue);
            }

            // Date & Time (black, bold, big)
            if (lblDateTime == null)
            {
                lblDateTime = new Label
                {
                    AutoSize = true,
                    ForeColor = Color.FromArgb(0, 0, 0),
                    BackColor = Color.Transparent,
                    Font = new Font("Segoe UI", 11f, FontStyle.Bold),
                    TextAlign = ContentAlignment.MiddleRight
                };
                Controls.Add(lblDateTime);
            }
        }

        protected override void OnFormClosed(FormClosedEventArgs e)
        {
            _dateTimeTimer?.Stop();
            base.OnFormClosed(e);
        }

        private void Statistics_Load(object sender, EventArgs e)
        {
            // Wire chart painting and tooltip
            panel1.Paint += panel1_Paint;
            panel1.MouseMove += panel1_MouseMove;

            // DATE & TIME: placed **above the chart** (top‑right corner of form)
            lblDateTime.Top = 6;
            lblDateTime.Left = Width - lblDateTime.Width - 12;

            // TOTAL LABELS: below the chart, near Monday area
            int marginLeft = 60;
            int panelW = panel1.Width;
            int chartW = panelW - marginLeft - 20;
            int barCount = _days.Length;
            float gap = chartW / (float)barCount;

            int bottomOffset = panel1.Bottom + 16;
            int xLeft = (int)(marginLeft + gap * 0.5f);  // under Monday

            lblTotalReservations.Location = new Point(xLeft, bottomOffset);
            lblTotalRevenue.Location = new Point(xLeft, bottomOffset + 26);

            // Start timer + load data
            UpdateDateTime();
            _dateTimeTimer.Start();
            RefreshChart();
        }

        public void RefreshChart()
        {
            LoadWeeklyDataFromReservation();
            panel1?.Invalidate();
        }

        private void UpdateDateTime()
        {
            string formatted = PhilippineNow.ToString("dd/MM/yyyy - HH:mm");
            if (lblDateTime?.InvokeRequired == true)
                lblDateTime.Invoke(new Action(() => lblDateTime.Text = formatted));
            else
                lblDateTime.Text = formatted;

            // Adjust position
            if (!IsDisposed && lblDateTime?.Visible == true)
            {
                lblDateTime.Left = ClientSize.Width - lblDateTime.Width - 12;
            }
        }

        private void LoadWeeklyDataFromReservation()
        {
            _weeklyData = _days.ToDictionary(d => d, d => 0);

            var reservations = Reservation.AllReservations;

            DateTime today = PhilippineToday;
            int diff = (7 + (today.DayOfWeek - DayOfWeek.Monday)) % 7;
            DateTime weekStart = today.AddDays(-diff);
            DateTime weekEnd = weekStart.AddDays(6);
            _lastWeekStart = weekStart;

            _totalReservations = 0;
            _totalRevenue = 0m;

            foreach (var entry in reservations)
            {
                // Try exact format first, then general parse
                bool parsed = DateTime.TryParseExact(
                    entry.DateTime,
                    "MM/dd/yyyy hh:mm tt",
                    CultureInfo.InvariantCulture,
                    DateTimeStyles.None,
                    out DateTime resDate);

                if (!parsed)
                    parsed = DateTime.TryParse(
                        entry.DateTime,
                        CultureInfo.InvariantCulture,
                        DateTimeStyles.None,
                        out resDate);

                if (!parsed) continue;

                DateTime resDateTrunc = resDate.Date;
                if (resDateTrunc < weekStart || resDateTrunc > weekEnd) continue;

                string shortDay = resDate.DayOfWeek switch
                {
                    DayOfWeek.Monday => "Mon",
                    DayOfWeek.Tuesday => "Tue",
                    DayOfWeek.Wednesday => "Wed",
                    DayOfWeek.Thursday => "Thu",
                    DayOfWeek.Friday => "Fri",
                    DayOfWeek.Saturday => "Sat",
                    DayOfWeek.Sunday => "Sun",
                    _ => ""
                };

                if (_weeklyData.ContainsKey(shortDay))
                    _weeklyData[shortDay]++;

                _totalReservations++;

                if (decimal.TryParse(entry.Price.Replace("₱", "").Trim(), out decimal price))
                    _totalRevenue += price;
            }

            // Update stats labels (thread‑safe)
            if (lblTotalReservations?.InvokeRequired == true ||
                lblTotalRevenue?.InvokeRequired == true)
            {
                lblTotalReservations?.Invoke(new Action(() =>
                {
                    lblTotalReservations.Text = $"Total Reservations: {_totalReservations}";
                    lblTotalRevenue.Text = $"Total Revenue: ₱{_totalRevenue:N2}";
                }));
            }
            else
            {
                lblTotalReservations.Text = $"Total Reservations: {_totalReservations}";
                lblTotalRevenue.Text = $"Total Revenue: ₱{_totalRevenue:N2}";
            }

            panel1?.Invalidate();
        }

        private void panel1_MouseMove(object sender, MouseEventArgs e)
        {
            int marginLeft = 60, marginRight = 20, marginTop = 30, marginBottom = 50;
            int panelW = panel1.Width;
            int chartW = panelW - marginLeft - marginRight;
            int barCount = _days.Length;
            float gap = chartW / (float)barCount;
            float barWidth = gap * 0.55f;

            int hoveredIndex = -1;
            if (e.Y >= marginTop && e.Y <= panel1.Height - marginBottom)
                hoveredIndex = (int)((e.X - marginLeft) / gap);

            if (hoveredIndex >= 0 && hoveredIndex < barCount)
            {
                string day = _days[hoveredIndex];
                int count = _weeklyData[day];

                if (_hoveredDay != day)
                {
                    _hoveredDay = day;
                    toolTip1.SetToolTip(panel1, $"{day}: {count} reservations");
                }
            }
            else
            {
                _hoveredDay = "";
                toolTip1.SetToolTip(panel1, "");
            }
        }

        private void panel1_Paint(object sender, PaintEventArgs e)
        {
            Graphics g = e.Graphics;
            // Dark professional panel background
            g.Clear(Color.FromArgb(18, 30, 48));

            int panelW = panel1.Width;
            int panelH = panel1.Height;
            int marginLeft = 60, marginRight = 20, marginTop = 30, marginBottom = 50;
            int chartW = panelW - marginLeft - marginRight;
            int chartH = panelH - marginTop - marginBottom;

            int maxVal = Math.Max(1, _weeklyData.Values.DefaultIfEmpty(0).Max());
            int gridLines = 5;
            int step = Math.Max(1, (int)Math.Ceiling(maxVal / (float)gridLines));
            int roundedMax = step * gridLines;

            // Grid labels (BOLD)
            using var gridFontBold = new Font("Segoe UI", 9f, FontStyle.Bold);
            using var gridPen = new Pen(Color.FromArgb(45, 255, 255, 255)) { DashStyle = System.Drawing.Drawing2D.DashStyle.Dash };
            for (int i = 0; i <= gridLines; i++)
            {
                int labelVal = step * i;
                float gy = marginTop + chartH - (chartH * i / (float)gridLines);
                g.DrawLine(gridPen, marginLeft, gy, marginLeft + chartW, gy);

                using var gridBrush = new SolidBrush(Color.FromArgb(140, 200, 200, 220));
                string lblStr = labelVal.ToString();
                SizeF sz = g.MeasureString(lblStr, gridFontBold);
                g.DrawString(lblStr, gridFontBold, gridBrush,
                    marginLeft - sz.Width - 6, gy - sz.Height / 2);
            }

            if (_weeklyData.Count > 0)
            {
                int barCount = _days.Length;
                float gap = chartW / (float)barCount;
                float barWidth = gap * 0.55f;

                string todayShort = PhilippineToday.DayOfWeek switch
                {
                    DayOfWeek.Monday => "Mon",
                    DayOfWeek.Tuesday => "Tue",
                    DayOfWeek.Wednesday => "Wed",
                    DayOfWeek.Thursday => "Thu",
                    DayOfWeek.Friday => "Fri",
                    DayOfWeek.Saturday => "Sat",
                    DayOfWeek.Sunday => "Sun",
                    _ => ""
                };

                // Soft pastel bar colors
                Color[] topColors =
                {
                    Color.FromArgb(255, 110, 110),
                    Color.FromArgb(255, 150, 80),
                    Color.FromArgb(255, 190, 90),
                    Color.FromArgb(60, 180, 140),
                    Color.FromArgb(70, 130, 230),
                    Color.FromArgb(140, 100, 230),
                    Color.FromArgb(230, 90, 230)
                };

                for (int i = 0; i < barCount; i++)
                {
                    string day = _days[i];
                    int count = _weeklyData[day];

                    float barH = chartH * (count / (float)roundedMax);
                    float x = marginLeft + gap * i + (gap - barWidth) / 2f;
                    float y = marginTop + chartH - barH;

                    if (barH < 2) barH = 2;

                    Color top = topColors[i % topColors.Length];
                    Color bot = Color.FromArgb(60, top.R / 4, top.G / 4, top.B / 4);

                    using var grad = new System.Drawing.Drawing2D.LinearGradientBrush(
                        new PointF(x, y), new PointF(x, y + barH), top, bot);
                    g.FillRectangle(grad, new RectangleF(x, y, barWidth, barH));

                    using var barPen = new Pen(Color.FromArgb(80, top), 1f);
                    g.DrawRectangle(barPen, x, y, barWidth, barH);

                    using var capBrush = new SolidBrush(Color.FromArgb(120, top));
                    g.FillRectangle(capBrush, x, y, barWidth, 3f);

                    if (count > 0)
                    {
                        // Value above bar (BOLD)
                        using var valFont = new Font("Segoe UI", 10f, FontStyle.Bold);
                        using var valBrush = new SolidBrush(Color.White);
                        string valStr = count.ToString();
                        SizeF vsz = g.MeasureString(valStr, valFont);
                        g.DrawString(valStr, valFont, valBrush,
                            x + barWidth / 2 - vsz.Width / 2, y - vsz.Height - 3);
                    }
                }

                // Day labels at the bottom (BOLD)
                using var dayFontBold = new Font("Segoe UI", 9f, FontStyle.Bold);
                for (int i = 0; i < barCount; i++)
                {
                    string day = _days[i];
                    float x = marginLeft + gap * i + gap / 2f;
                    float y = marginTop + chartH + 12;

                    using var dayBrush = new SolidBrush(day == todayShort
                        ? Color.White
                        : Color.FromArgb(180, 200, 200, 220));

                    SizeF dsz = g.MeasureString(day, dayFontBold);
                    g.DrawString(day, dayFontBold, dayBrush, x - dsz.Width / 2, y);
                }
            }
        }

        private void DebugReservations()
        {
            var reservations = Reservation.AllReservations;
            DateTime today = PhilippineToday;
            int diff = (7 + (today.DayOfWeek - DayOfWeek.Monday)) % 7;
            DateTime weekStart = today.AddDays(-diff);
            DateTime weekEnd = weekStart.AddDays(6);

            string msg = $"Today: {today:MM/dd/yyyy}\n";
            msg += $"Week: {weekStart:MM/dd/yyyy} to {weekEnd:MM/dd/yyyy}\n";
            msg += $"Total entries in reservations: {reservations.Count}\n\n";

            foreach (var entry in reservations)
            {
                msg += $"Raw: '{entry.DateTime}'\n";
                if (DateTime.TryParse(entry.DateTime, out DateTime d2))
                    msg += $"  Parsed: {d2:MM/dd/yyyy HH:mm}\n\n";
                else
                    msg += "  Parsed: FAIL\n\n";
            }

            MessageBox.Show(msg, "Debug Info");
        }

        public void AddReservation(Reservation.ReservationData entry)
        {
            try
            {
                LoadWeeklyDataFromReservation();
                RefreshChart();
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"Statistics.AddReservation error: {ex.Message}");
            }
        }

        public void ReloadReservations()
        {
            try
            {
                LoadWeeklyDataFromReservation();
                RefreshChart();
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"Statistics.ReloadReservations error: {ex.Message}");
            }
        }
    }
}
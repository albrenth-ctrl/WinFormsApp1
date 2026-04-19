using System;
using System.Drawing;
using System.Windows.Forms;
using static WinFormsApp1.Reservation;

namespace WinFormsApp1
{
    public partial class Form3 : Form
    {
     

        private string username = "";
        private string password = "";
        private string fullName = "";
        private string email = "";
        private string phone = "";
        private string _imagePath = "";

        private Reservation _reservationForm;
        private Admin _adminForm;
        private History _historyForm;
        private Statistics _statisticsForm;


        public Panel Panel3 => panel3;

        public Form3()
        {
            InitializeComponent();
            StartPosition = FormStartPosition.CenterScreen;
            SetupUI();
            InitForms(); // ✅ MUST be called here
        }

        public Form3(string username, string password, string fullName, string email, string phone)
        {
            InitializeComponent();
            SetupUI();
            InitForms(); // ✅ MUST be called here too
            this.username = username;
            this.password = password;
            this.fullName = fullName;
            this.email = email;
            this.phone = phone;
        }

        private void InitForms()
        {
            _reservationForm = new Reservation();
            _adminForm = new Admin();
            _historyForm = new History();
            _statisticsForm = new Statistics();

            SharedData.ReservationForm = _reservationForm;
            SharedData.AdminForm = _adminForm;
            SharedData.HistoryForm = _historyForm;
            SharedData.StatisticsForm = _statisticsForm;
        }

        private void SetupUI()
        {
            StartPosition = FormStartPosition.CenterScreen;
            panel1.BackColor = Color.Transparent;
            panel2.BackColor = Color.Transparent;
            panel3.BackColor = Color.Transparent;
            this.BackColor = Color.Black;
        }

        public void SetProfileData(string username, string password, string fullname,
                                     string email, string phone, string imagePath)
        {
            this.username = username;
            this.password = password;
            this.fullName = fullname;
            this.email = email;
            this.phone = phone;
            this._imagePath = imagePath;
        }

        private void ShowInPanel(Form form)
        {
            foreach (Control ctrl in panel3.Controls)
                ctrl.Hide();

            if (!panel3.Controls.Contains(form))
            {
                form.TopLevel = false;
                form.FormBorderStyle = FormBorderStyle.None;
                form.Dock = DockStyle.Fill;
                panel3.Controls.Add(form);
            }

            form.Show();
            form.BringToFront();
        }

        private void Form3_Load(object sender, EventArgs e) { }

        // ✅ All buttons reuse the same instance
        private void label1_Click(object sender, EventArgs e)
        {
            if (SharedData.ReservationForm == null)
            {
                // First time: create and cache
                var form = new Reservation();
                SharedData.ReservationForm = form;
            }

            // Always show the same instance
            ShowInPanel(SharedData.ReservationForm);

        }

        private void button2_Click(object sender, EventArgs e)
        {
            if (SharedData.AdminForm == null)
    {
        // First time: create and cache the Admin form
        var form = new Admin();
        SharedData.AdminForm = form;
    }

    // Always show the same Admin instance
    ShowInPanel(SharedData.AdminForm);

        }

        private void button4_Click(object sender, EventArgs e)
        {

            var form = new History();
            SharedData.HistoryForm = form;       // ✅ register
            ShowInPanel(form);

        }

        private void button3_Click(object sender, EventArgs e)
        {
            this.Hide();
            Form1 f1 = new Form1();
            f1.FormClosed += (s, args) => this.Show();
            f1.Show();
        }

        private void button5_Click(object sender, EventArgs e)
        {
            panel3.Controls.Clear();
            Profilepage s = new Profilepage();
            s.SetProfileData(username, password, fullName, email, phone, _imagePath);
            s.TopLevel = false;
            s.FormBorderStyle = FormBorderStyle.None;
            s.Dock = DockStyle.Fill;
            panel3.Controls.Add(s);
            s.BringToFront();
            s.Show();
        }

        private void panel3_Paint(object sender, PaintEventArgs e) { }

        private void button6_Click(object sender, EventArgs e)
        {
            _statisticsForm.RefreshChart(); // ✅ always reload before showing
            ShowInPanel(_statisticsForm);
        }
    }
}
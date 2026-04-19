using System.IO;
using System.Security.Cryptography;
using System.Text;
using System.Text.Json;

namespace WinFormsApp1
{
    public partial class Form1 : Form
    {
        private string? registeredUsername;
        private string? registeredPassword;
        private Color originalColorBtn1;
        private Size originalSizeBtn1;

        private Color originalColorBtn2;
        private Size originalSizeBtn2;
        private string _fullname = "";
        private string _email = "";
        private string _phone = "";
        private string _imagePath = "";

        private readonly string credentialsFilePath = Path.Combine(
            Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData),
            "WinFormsApp1", "credentials.dat");

        // ✅ Same profile path as Form2 and Profilepage
        private readonly string _profileFilePath = Path.Combine(
            Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData),
            "WinFormsApp1", "profile.json");
       // store the original color
        private Size originalSize;

        public Form1()
        {
            InitializeComponent();
            originalColorBtn1 = button1.BackColor;
            originalSizeBtn1 = button1.Size;

            originalColorBtn2 = button2.BackColor;
            originalSizeBtn2 = button2.Size;

            // 🔥 CONNECT EVENTS HERE
            button1.MouseEnter += button1_MouseEnter;
            button1.MouseLeave += button1_MouseLeave;

            button2.MouseEnter += button2_MouseEnter;
            button2.MouseLeave += button2_MouseLeave;

            // Optional better visuals
            button1.FlatStyle = FlatStyle.Flat;
            button2.FlatStyle = FlatStyle.Flat;

            StartPosition = FormStartPosition.CenterScreen;
            LoadCredentials();
            LoadProfileFromDisk();
            // ✅ Load profile data on startup
           

        }

        // ✅ Called by Form2 after signup
        public void SetSignupData(string username, string password, string fullname,
                                  string email, string phone, string imagePath)
        {
            _fullname = fullname;
            _email = email;
            _phone = phone;
            _imagePath = imagePath;

            SetCredentials(username, password);
        }
       
        private void button2_MouseEnter(object sender, EventArgs e)
        {
            button2.BackColor = Color.LightBlue;
            button2.Size = new Size((int)(originalSizeBtn2.Width * 1.1), (int)(originalSizeBtn2.Height * 1.1));
            button2.Location = new Point(
                button2.Location.X - (button2.Size.Width - originalSizeBtn2.Width) / 2,
                button2.Location.Y - (button2.Size.Height - originalSizeBtn2.Height) / 2);
        }

        private void button2_MouseLeave(object sender, EventArgs e)
        {
            button2.BackColor = originalColorBtn2;
            button2.Size = originalSizeBtn2;
            button2.Location = new Point(
                button2.Location.X + (int)(originalSizeBtn2.Width * 0.1) / 2,
                button2.Location.Y + (int)(originalSizeBtn2.Height * 0.1) / 2);
        }
        private void button1_MouseEnter(object sender, EventArgs e)
        {
            button1.BackColor = Color.LightBlue;
            button1.Size = new Size((int)(originalSizeBtn1.Width * 1.1), (int)(originalSizeBtn1.Height * 1.1));
            button1.Location = new Point(
                button1.Location.X - (button1.Size.Width - originalSizeBtn1.Width) / 2,
                button1.Location.Y - (button1.Size.Height - originalSizeBtn1.Height) / 2);
        }

        private void button1_MouseLeave(object sender, EventArgs e)
        {
            button1.BackColor = originalColorBtn1;
            button1.Size = originalSizeBtn1;
            button1.Location = new Point(
                button1.Location.X + (int)(originalSizeBtn1.Width * 0.1) / 2,
                button1.Location.Y + (int)(originalSizeBtn1.Height * 0.1) / 2);
        }
        public void SetCredentials(string username, string password)
        {
            registeredUsername = username;
            registeredPassword = password;
            try
            {
                SaveCredentials();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Failed to save credentials: {ex.Message}", "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
                throw;
            }
        }

        // ✅ Load profile data from disk (same file as Profilepage and Form2)
        private void LoadProfileFromDisk()
        {
            try
            {
                if (!File.Exists(_profileFilePath)) return;

                var json = File.ReadAllText(_profileFilePath);
                var doc = JsonSerializer.Deserialize<ProfileDto>(json);

                if (doc != null)
                {
                    _fullname = doc.Fullname;
                    _email = doc.Email;
                    _phone = doc.Phone;
                    _imagePath = doc.ImagePath;

                    // ✅ Also sync credentials from profile if not already loaded
                    if (string.IsNullOrEmpty(registeredUsername))
                        registeredUsername = doc.Username;
                    if (string.IsNullOrEmpty(registeredPassword))
                        registeredPassword = doc.Password;
                }
            }
            catch
            {
                // Silently ignore — profile may not exist yet on first run
            }
        }

        private void button1_Click(object sender, EventArgs e)
        {
            this.Hide();
            Form2 f2 = new Form2();
            f2.FormClosed += (s, args) => this.Show();
            f2.Show();
        }

        private void button2_Click(object sender, EventArgs e)
        {
            var enteredUser = Inusername.Text;
            var enteredPass = textBox2.Text;

            if (string.IsNullOrWhiteSpace(enteredUser) || string.IsNullOrWhiteSpace(enteredPass))
            {
                Inusername.Text = null;
                textBox2.Text = null;
                MessageBox.Show("All fields must be filled out 😞", "Validation Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (string.IsNullOrEmpty(registeredUsername) || string.IsNullOrEmpty(registeredPassword))
            {
                MessageBox.Show("No registered user. Please sign up first.", "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            bool userMatch = enteredUser == registeredUsername;
            bool passMatch = enteredPass == registeredPassword;

            if (userMatch && passMatch)
            {
                MessageBox.Show("Login successful.", "Success",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);

                // ✅ Reload latest profile from disk before passing to Form3
                // This ensures updated data from Profilepage.buttonsave is used
                LoadProfileFromDisk();

                Form3 f3 = new Form3();
                f3.SetProfileData(
                    registeredUsername,
                    registeredPassword,
                    _fullname,
                    _email,
                    _phone,
                    _imagePath
                );
                f3.FormClosed += (s, args) => this.Show();
                f3.Show();
                this.Hide();
            }
            else
            {
                if (!userMatch) Inusername.Text = null;
                if (!passMatch) textBox2.Text = null;

                MessageBox.Show("Invalid username or password 😞", "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void SaveCredentials()
        {
            var dir = Path.GetDirectoryName(credentialsFilePath);
            if (!Directory.Exists(dir)) Directory.CreateDirectory(dir!);

            var obj = new { Username = registeredUsername ?? string.Empty, Password = registeredPassword ?? string.Empty };
            var json = JsonSerializer.Serialize(obj);
            var bytes = Encoding.UTF8.GetBytes(json);
            var protectedBytes = ProtectedData.Protect(bytes, null, DataProtectionScope.CurrentUser);
            File.WriteAllBytes(credentialsFilePath, protectedBytes);
        }

        private void LoadCredentials()
        {
            try
            {
                if (!File.Exists(credentialsFilePath)) return;
                var protectedBytes = File.ReadAllBytes(credentialsFilePath);
                var bytes = ProtectedData.Unprotect(protectedBytes, null, DataProtectionScope.CurrentUser);
                var json = Encoding.UTF8.GetString(bytes);
                var doc = JsonSerializer.Deserialize<CredentialDto>(json);
                if (doc != null)
                {
                    registeredUsername = doc.Username;
                    registeredPassword = doc.Password;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Failed to load credentials: {ex.Message}", "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
                throw;
            }
        }

        private sealed class CredentialDto
        {
            public string Username { get; set; } = string.Empty;
            public string Password { get; set; } = string.Empty;
        }

        // ✅ Must match ProfileDto in Form2 and Profilepage
        private sealed class ProfileDto
        {
            public string Username { get; set; } = string.Empty;
            public string Password { get; set; } = string.Empty;
            public string Fullname { get; set; } = string.Empty;
            public string Email { get; set; } = string.Empty;
            public string Phone { get; set; } = string.Empty;
            public string ImagePath { get; set; } = string.Empty;
        }

        private void checkBox1_CheckedChanged(object sender, EventArgs e)
        {
            textBox2.UseSystemPasswordChar = !textBox2.UseSystemPasswordChar;
        }

        private void label1_Click(object sender, EventArgs e) { }
        private void Inusername_TextChanged(object sender, EventArgs e) { }
        private void Inpassword_TextChanged(object sender, EventArgs e) { }
        private void label2_Click(object sender, EventArgs e) { }
        private void panel1_Paint(object sender, PaintEventArgs e) { }
        private void label4_Click(object sender, EventArgs e) { }
        private void panel2_Paint(object sender, PaintEventArgs e) { }
        private void panel2_Paint_1(object sender, PaintEventArgs e) { }
        private void Form1_Load(object sender, EventArgs e) { }
        private void label3_Click(object sender, EventArgs e) { }
        private void label5_Click(object sender, EventArgs e) { }
        private void label6_Click(object sender, EventArgs e) { }
        private void label5_Click_1(object sender, EventArgs e) { }
    }
}
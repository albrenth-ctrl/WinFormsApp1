using Microsoft.VisualBasic.ApplicationServices;
using System;
using System.Drawing;
using System.Drawing.Imaging;
using System.IO;
using System.Text.Json;
using System.Windows.Forms;

namespace WinFormsApp1
{
    public partial class Profilepage : Form
    {
        private string _origUsername = "";
        private string _origPassword = "";
        private string _origFullname = "";
        private string _origEmail = "";
        private string _origPhone = "";
        private string _origImagePath = "";
        private Image _origImage = null;

        // ✅ Path where profile data is saved on disk
        private readonly string _profileFilePath = Path.Combine(
            Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData),
            "WinFormsApp1", "profile.json");

        public Profilepage()
        {
            InitializeComponent();
            StartPosition = FormStartPosition.CenterScreen;
            textBoxphone.KeyPress += textBoxphone_KeyPress;
        }

        // ✅ Called by Form3 to paste all data into textboxes
        public void SetProfileData(string username, string password, string fullname,
                                   string email, string phone, string imagePath)
        {
            // ✅ First try loading from disk — saved data takes priority
            var saved = LoadProfileFromDisk();
            if (saved != null)
            {
                username = saved.Username;
                password = saved.Password;
                fullname = saved.Fullname;
                email = saved.Email;
                phone = saved.Phone;
                imagePath = saved.ImagePath;
            }

            _origUsername = username;
            _origPassword = password;
            _origFullname = fullname;
            _origEmail = email;
            _origPhone = phone;
            _origImagePath = imagePath;

            UsernametextBox.Text = username;
            PasswordtextBox.Text = password;
            textBoxfullname.Text = fullname;
            textBoxemail.Text = email;
            textBoxphone.Text = phone;

            // ✅ Load profile image
            if (!string.IsNullOrEmpty(imagePath) && File.Exists(imagePath))
            {
                using (var temp = Image.FromFile(imagePath))
                {
                    pictureBox1.Image = new Bitmap(temp);
                    _origImage = new Bitmap(temp);
                }
                pictureBox1.SizeMode = PictureBoxSizeMode.StretchImage;
            }
        }
        private void textBoxphone_KeyPress(object sender, KeyPressEventArgs e)
        {
            // Allow control keys (like backspace)
            if (char.IsControl(e.KeyChar))
                return;

            // Allow only digits
            if (!char.IsDigit(e.KeyChar))
            {
                e.Handled = true; // Ignore non-numeric input
                MessageBox.Show("Only numbers are allowed!", "Input Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            // Optional: limit to 11 digits
            if (textBoxphone.Text.Length >= 11)
            {
                e.Handled = true;
                MessageBox.Show("Maximum 11 digits allowed!", "Input Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }
        // ✅ Save profile data to disk as JSON
        private void SaveProfileToDisk(string username, string password, string fullname,
                                       string email, string phone, string imagePath)
        {
            try
            {
                var dir = Path.GetDirectoryName(_profileFilePath);
                if (!Directory.Exists(dir))
                    Directory.CreateDirectory(dir!);

                var profile = new ProfileDto
                {
                    Username = username,
                    Password = password,
                    Fullname = fullname,
                    Email = email,
                    Phone = phone,
                    ImagePath = imagePath
                };

                var json = JsonSerializer.Serialize(profile);
                File.WriteAllText(_profileFilePath, json);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error saving profile to disk: " + ex.Message, "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // ✅ Load profile data from disk
        private ProfileDto? LoadProfileFromDisk()
        {
            try
            {
                if (!File.Exists(_profileFilePath)) return null;
                var json = File.ReadAllText(_profileFilePath);
                return JsonSerializer.Deserialize<ProfileDto>(json);
            }
            catch
            {
                return null;
            }
        }

        // ✅ Finds Form1 in open forms and updates its credentials
        private void UpdateForm1Credentials(string username, string password)
        {
            foreach (Form form in Application.OpenForms)
            {
                if (form is Form1 f1)
                {
                    f1.SetCredentials(username, password);
                    break;
                }
            }
        }

        // ✅ Shared save logic
        private bool SaveProfile()
        {
            string username = UsernametextBox.Text.Trim();
            string password = PasswordtextBox.Text.Trim();
            string fullname = textBoxfullname.Text.Trim();
            string email = textBoxemail.Text.Trim();
            string phone = textBoxphone.Text.Trim();

            // ✅ Validation
            if (string.IsNullOrWhiteSpace(username) || string.IsNullOrWhiteSpace(password)
                || string.IsNullOrWhiteSpace(fullname) || string.IsNullOrWhiteSpace(email)
                || string.IsNullOrWhiteSpace(phone))
            {
                MessageBox.Show("All fields must be filled.", "Validation Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return false;
            }

            if (password.Length < 8)
            {
                MessageBox.Show("Password must be at least 8 characters.", "Validation Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return false;
            }

            // ✅ Save image if present
            string imagePath = _origImagePath;
            if (pictureBox1.Image != null)
            {
                string folderPath = @"C:\SavedImages\";
                if (!Directory.Exists(folderPath))
                    Directory.CreateDirectory(folderPath);

                string fileName = "Profile_" + DateTime.Now.Ticks + ".png";
                string fullPath = Path.Combine(folderPath, fileName);
                pictureBox1.Image.Save(fullPath, ImageFormat.Png);
                imagePath = fullPath;

                using (var temp = Image.FromFile(fullPath))
                    _origImage = new Bitmap(temp);
            }

            // ✅ Update stored originals
            _origUsername = username;
            _origPassword = password;
            _origFullname = fullname;
            _origEmail = email;
            _origPhone = phone;
            _origImagePath = imagePath;

            // ✅ Save to disk so data persists across form navigation
            SaveProfileToDisk(username, password, fullname, email, phone, imagePath);

            // ✅ Update Form1 credentials so new login works
            UpdateForm1Credentials(username, password);

            MessageBox.Show("Profile saved successfully!", "Saved",
                MessageBoxButtons.OK, MessageBoxIcon.Information);

            return true;
        }

        private void buttonsave_Click(object sender, EventArgs e)
        {
            try { SaveProfile(); }
            catch (Exception ex)
            {
                MessageBox.Show("Error saving profile: " + ex.Message, "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void button2_Click(object sender, EventArgs e)
        {
            try { SaveProfile(); }
            catch (Exception ex)
            {
                MessageBox.Show("Error saving profile: " + ex.Message, "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void buttonundo_Click(object sender, EventArgs e)
        {
            UsernametextBox.Text = _origUsername;
            PasswordtextBox.Text = _origPassword;
            textBoxfullname.Text = _origFullname;
            textBoxemail.Text = _origEmail;
            textBoxphone.Text = _origPhone;

            if (_origImage != null)
            {
                pictureBox1.Image = new Bitmap(_origImage);
                pictureBox1.SizeMode = PictureBoxSizeMode.StretchImage;
            }

            MessageBox.Show("Changes undone.", "Undo",
                MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void pictureBox1_Click(object sender, EventArgs e)
        {
            OpenFileDialog ofd = new OpenFileDialog();
            ofd.Title = "Select Profile Image";
            ofd.Filter = "Image Files|*.jpg;*.jpeg;*.png;*.bmp";

            if (ofd.ShowDialog() == DialogResult.OK)
            {
                try
                {
                    using (var temp = Image.FromFile(ofd.FileName))
                        pictureBox1.Image = new Bitmap(temp);
                    pictureBox1.SizeMode = PictureBoxSizeMode.StretchImage;
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Error loading image: " + ex.Message, "Error",
                        MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private void button3_Click(object sender, EventArgs e)
        {
            OpenFileDialog ofd = new OpenFileDialog();
            ofd.Title = "Select an Image";
            ofd.Filter = "Image Files|*.jpg;*.jpeg;*.png;*.bmp";

            if (ofd.ShowDialog() == DialogResult.OK)
            {
                try
                {
                    using (var temp = Image.FromFile(ofd.FileName))
                        pictureBox1.Image = new Bitmap(temp);
                    pictureBox1.SizeMode = PictureBoxSizeMode.StretchImage;
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Error loading image: " + ex.Message);
                }
            }
        }

        private void button4_Click(object sender, EventArgs e)
        {
            if (pictureBox1.Image == null)
            {
                MessageBox.Show("No image selected!");
                return;
            }

            try
            {
                string folderPath = @"C:\SavedImages\";
                if (!Directory.Exists(folderPath))
                    Directory.CreateDirectory(folderPath);

                string fileName = "Image_" + DateTime.Now.Ticks + ".png";
                string fullPath = Path.Combine(folderPath, fileName);
                pictureBox1.Image.Save(fullPath, ImageFormat.Png);
                MessageBox.Show("Image saved successfully!\n" + fullPath);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error saving image: " + ex.Message);
            }
        }

        private void checkBox3_CheckedChanged(object sender, EventArgs e)
        {
            PasswordtextBox.UseSystemPasswordChar = !checkBox3.Checked;
        }

        private void UsernametextBox_TextChanged(object sender, EventArgs e) { }
        private void PasswordtextBox_TextChanged(object sender, EventArgs e) { }
        private void textBoxfullname_TextChanged(object sender, EventArgs e) { }
        private void textBoxemail_TextChanged(object sender, EventArgs e) { }
        private void textBoxphone_TextChanged(object sender, EventArgs e) { }
        private void Profilepage_Load(object sender, EventArgs e) { }

        // ✅ DTO for JSON serialization
        private sealed class ProfileDto
        {
            public string Username { get; set; } = string.Empty;
            public string Password { get; set; } = string.Empty;
            public string Fullname { get; set; } = string.Empty;
            public string Email { get; set; } = string.Empty;
            public string Phone { get; set; } = string.Empty;
            public string ImagePath { get; set; } = string.Empty;
        }
    }
}

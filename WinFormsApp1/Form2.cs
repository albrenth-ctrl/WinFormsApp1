using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Drawing.Imaging;
using System.IO;
using System.Text;
using System.Text.Json;
using System.Windows.Forms;

namespace WinFormsApp1
{
    public partial class Form2 : Form
    {
        string savedImagePath = "";

        private string _username = "";
        private string _password = "";
        private string _fullname = "";
        private string _email = "";
        private string _phone = "";

        // ✅ Same profile path as Profilepage
        private readonly string _profileFilePath = Path.Combine(
            Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData),
            "WinFormsApp1", "profile.json");

        public Form2()
        {
            InitializeComponent();
            StartPosition = FormStartPosition.CenterScreen;
            textBoxphone.KeyPress += textBox3_KeyPress;
        }

        // ✅ Save profile data to disk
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
                MessageBox.Show("Error saving profile data: " + ex.Message, "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void button2_Click(object sender, EventArgs e)
        {
            try
            {
                string username = UsernametextBox.Text;
                string password = PasswordtextBox.Text;
                string fullname = textBoxfullname.Text;
                string email = textBoxemail.Text;
                string phone = textBoxphone.Text;

                // ✅ Validation
                if (string.IsNullOrWhiteSpace(username) || string.IsNullOrWhiteSpace(password)
                    || string.IsNullOrWhiteSpace(fullname) || string.IsNullOrWhiteSpace(email)
                    || string.IsNullOrWhiteSpace(phone)
                    || (!checkBox1.Checked && !checkBox2.Checked))
                {
                    UsernametextBox.Text = null;
                    PasswordtextBox.Text = null;
                    textBoxfullname.Text = null;
                    textBoxemail.Text = null;
                    textBoxphone.Text = null;
                    checkBox1.Checked = false;
                    checkBox2.Checked = false;

                    MessageBox.Show("All fields must be filled 😞", "Validation Error",
                        MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                if (password.Length < 8)
                {
                    MessageBox.Show("Password must be at least 8 characters.", "Validation Error",
                        MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                // ✅ Save image if selected
                string finalImagePath = "";
                if (pictureBox1.Image != null)
                {
                    string folderPath = @"C:\SavedImages\";
                    if (!Directory.Exists(folderPath))
                        Directory.CreateDirectory(folderPath);

                    string fileName = "Image_" + DateTime.Now.Ticks + ".png";
                    finalImagePath = Path.Combine(folderPath, fileName);
                    pictureBox1.Image.Save(finalImagePath, ImageFormat.Png);
                    savedImagePath = finalImagePath;
                }

                // ✅ Store locally
                _username = username;
                _password = password;
                _fullname = fullname;
                _email = email;
                _phone = phone;

                // ✅ Save all profile data to disk immediately on signup
                SaveProfileToDisk(_username, _password, _fullname, _email, _phone, savedImagePath);

                MessageBox.Show("Signup Successful! Please log in.", "Success",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);

                // ✅ Go to Form1 (Login)
                Form1 f1 = new Form1();
                f1.SetSignupData(_username, _password, _fullname, _email, _phone, savedImagePath);
                f1.FormClosed += (s, args) => this.Close();
                f1.Show();
                this.Hide();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"An unexpected error occurred: {ex.Message}", "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void button1_Click(object sender, EventArgs e)
        {
            try
            {
                this.Hide();
                Form1 f1 = new Form1();
                f1.SetCredentials(UsernametextBox.Text, PasswordtextBox.Text);
                f1.FormClosed += (s, args) => this.Show();
                f1.Show();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"An unexpected error occurred: {ex.Message}", "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        public void SetProfileData(string username, string password, string fullname,
                                   string email, string phone, string imagePath)
        {
            UsernametextBox.Text = username;
            PasswordtextBox.Text = password;
            textBoxfullname.Text = fullname;
            textBoxemail.Text = email;
            textBoxphone.Text = phone;

            if (!string.IsNullOrEmpty(imagePath) && File.Exists(imagePath))
            {
                using (var temp = Image.FromFile(imagePath))
                    pictureBox1.Image = new Bitmap(temp);
                pictureBox1.SizeMode = PictureBoxSizeMode.StretchImage;
            }
        }

        private void showPasswordButton_Click(object sender, EventArgs e)
        {
            try
            {
                PasswordtextBox.UseSystemPasswordChar = !PasswordtextBox.UseSystemPasswordChar;
                showPasswordButton.Text = PasswordtextBox.UseSystemPasswordChar ? "Show" : "Hide";
            }
            catch (Exception ex)
            {
                MessageBox.Show($"An unexpected error occurred: {ex.Message}", "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void checkBox3_CheckedChanged_1(object sender, EventArgs e)
        {
            try
            {
                PasswordtextBox.UseSystemPasswordChar = !PasswordtextBox.UseSystemPasswordChar;
                showPasswordButton.Text = PasswordtextBox.UseSystemPasswordChar ? "Show" : "Hide";
            }
            catch (Exception ex)
            {
                MessageBox.Show($"An unexpected error occurred: {ex.Message}", "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void button2_Click_1(object sender, EventArgs e)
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

        private void button3_Click(object sender, EventArgs e)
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

        private void textBox3_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (!char.IsControl(e.KeyChar) && !char.IsDigit(e.KeyChar))
            {
                e.Handled = true;
                MessageBox.Show("Only numbers are allowed!", "Input Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (!char.IsControl(e.KeyChar) && textBoxphone.Text.Length >= 11)
            {
                e.Handled = true;
                MessageBox.Show("Maximum 11 digits allowed!", "Input Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        // ✅ DTO for JSON serialization — must match Profilepage's ProfileDto
        private sealed class ProfileDto
        {
            public string Username { get; set; } = string.Empty;
            public string Password { get; set; } = string.Empty;
            public string Fullname { get; set; } = string.Empty;
            public string Email { get; set; } = string.Empty;
            public string Phone { get; set; } = string.Empty;
            public string ImagePath { get; set; } = string.Empty;
        }

        // Empty handlers kept for designer compatibility
        private void label1_Click(object sender, EventArgs e) { }
        private void label2_Click(object sender, EventArgs e) { }
        private void label3_Click(object sender, EventArgs e) { }
        private void label4_Click(object sender, EventArgs e) { }
        private void checkBox1_CheckedChanged(object sender, EventArgs e) { }
        private void checkBox2_CheckedChanged(object sender, EventArgs e) { }
        private void SignupUsername_TextChanged(object sender, EventArgs e) { }
        private void Signuppassword_TextChanged(object sender, EventArgs e) { }
        private void Signupbutton_TextChanged(object sender, EventArgs e) { }
        private void panel2_Paint(object sender, PaintEventArgs e) { }
        private void panel1_Paint(object sender, PaintEventArgs e) { }
        private void Form2_Load(object sender, EventArgs e) { }
        private void label5_Click(object sender, EventArgs e) { }
        private void label1_Click_1(object sender, EventArgs e) { }
        private void label6_Click(object sender, EventArgs e) { }
        private void label1_Click_2(object sender, EventArgs e) { }
        private void label7_Click(object sender, EventArgs e) { }
        private void textBox3_TextChanged(object sender, EventArgs e) { }
        private void textBox1_TextChanged(object sender, EventArgs e) { }
        private void textBox2_TextChanged(object sender, EventArgs e) { }
        private void checkBox1_CheckedChanged_1(object sender, EventArgs e) { }
        private void checkBox2_CheckedChanged_1(object sender, EventArgs e) { }
        private void panel2_Paint_1(object sender, PaintEventArgs e) { }
        private void textBox2_TextChanged_1(object sender, EventArgs e) { }
        private void label6_Click_1(object sender, EventArgs e) { }
        private void textBox1_TextChanged_1(object sender, EventArgs e) { }
        private void textBox3_TextChanged_1(object sender, EventArgs e) { }
        private void UsernametextBox_TextChanged(object sender, EventArgs e) { }
        private void label8_Click(object sender, EventArgs e) { }
        private void pictureBox1_Click(object sender, EventArgs e) { }
        private void textBoxfullname_TextChanged_1(object sender, EventArgs e) { }
        private void textBoxemail_TextChanged_1(object sender, EventArgs e) { }
        private void textBoxphone_TextChanged_1(object sender, EventArgs e) { }
    }
}
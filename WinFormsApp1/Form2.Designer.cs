namespace WinFormsApp1
{
    partial class Form2
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Form2));
            panel1 = new Panel();
            panel2 = new Panel();
            button3 = new Button();
            button2 = new Button();
            pictureBox1 = new PictureBox();
            label8 = new Label();
            textBoxphone = new TextBox();
            textBoxfullname = new TextBox();
            textBoxemail = new TextBox();
            label5 = new Label();
            checkBox3 = new CheckBox();
            Signupbutton = new Button();
            button1 = new Button();
            checkBox2 = new CheckBox();
            checkBox1 = new CheckBox();
            label4 = new Label();
            PasswordtextBox = new TextBox();
            UsernametextBox = new TextBox();
            showPasswordButton = new Button();
            panel2.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).BeginInit();
            SuspendLayout();
            // 
            // panel1
            // 
            panel1.AutoSizeMode = AutoSizeMode.GrowAndShrink;
            panel1.BackColor = Color.MintCream;
            panel1.BackgroundImageLayout = ImageLayout.Stretch;
            panel1.BorderStyle = BorderStyle.Fixed3D;
            panel1.Location = new Point(-10, -3);
            panel1.Name = "panel1";
            panel1.Size = new Size(386, 56);
            panel1.TabIndex = 0;
            // 
            // panel2
            // 
            panel2.AutoSizeMode = AutoSizeMode.GrowAndShrink;
            panel2.BackColor = SystemColors.ControlDark;
            panel2.BackgroundImage = (Image)resources.GetObject("panel2.BackgroundImage");
            panel2.BackgroundImageLayout = ImageLayout.Stretch;
            panel2.Controls.Add(button3);
            panel2.Controls.Add(button2);
            panel2.Controls.Add(pictureBox1);
            panel2.Controls.Add(label8);
            panel2.Controls.Add(textBoxphone);
            panel2.Controls.Add(textBoxfullname);
            panel2.Controls.Add(textBoxemail);
            panel2.Controls.Add(label5);
            panel2.Controls.Add(checkBox3);
            panel2.Controls.Add(Signupbutton);
            panel2.Controls.Add(button1);
            panel2.Controls.Add(checkBox2);
            panel2.Controls.Add(checkBox1);
            panel2.Controls.Add(label4);
            panel2.Controls.Add(PasswordtextBox);
            panel2.Controls.Add(UsernametextBox);
            panel2.Font = new Font("Segoe UI", 10F);
            panel2.Location = new Point(-10, -11);
            panel2.Name = "panel2";
            panel2.Size = new Size(702, 637);
            panel2.TabIndex = 1;
            panel2.Paint += panel2_Paint_1;
            // 
            // button3
            // 
            button3.BackgroundImage = (Image)resources.GetObject("button3.BackgroundImage");
            button3.BackgroundImageLayout = ImageLayout.Stretch;
            button3.Location = new Point(147, 245);
            button3.Name = "button3";
            button3.Size = new Size(56, 41);
            button3.TabIndex = 20;
            button3.UseVisualStyleBackColor = true;
            button3.Click += button3_Click;
            // 
            // button2
            // 
            button2.BackgroundImage = (Image)resources.GetObject("button2.BackgroundImage");
            button2.BackgroundImageLayout = ImageLayout.Stretch;
            button2.Location = new Point(22, 245);
            button2.Name = "button2";
            button2.Size = new Size(54, 41);
            button2.TabIndex = 19;
            button2.UseVisualStyleBackColor = true;
            button2.Click += button2_Click_1;
            // 
            // pictureBox1
            // 
            pictureBox1.Location = new Point(44, 48);
            pictureBox1.Name = "pictureBox1";
            pictureBox1.Size = new Size(133, 158);
            pictureBox1.TabIndex = 18;
            pictureBox1.TabStop = false;
            pictureBox1.Click += pictureBox1_Click;
            // 
            // label8
            // 
            label8.AutoSize = true;
            label8.BackColor = Color.Transparent;
            label8.Font = new Font("Segoe UI", 8F);
            label8.ForeColor = Color.White;
            label8.Location = new Point(571, 335);
            label8.Name = "label8";
            label8.Size = new Size(77, 21);
            label8.TabIndex = 17;
            label8.Text = "(optional)";
            label8.Click += label8_Click;
            // 
            // textBoxphone
            // 
            textBoxphone.Location = new Point(390, 471);
            textBoxphone.Name = "textBoxphone";
            textBoxphone.Size = new Size(258, 34);
            textBoxphone.TabIndex = 16;
            textBoxphone.TextChanged += textBoxphone_TextChanged_1;
            // 
            // textBoxfullname
            // 
            textBoxfullname.Location = new Point(390, 298);
            textBoxfullname.Name = "textBoxfullname";
            textBoxfullname.Size = new Size(258, 34);
            textBoxfullname.TabIndex = 15;
            textBoxfullname.TextChanged += textBoxfullname_TextChanged_1;
            // 
            // textBoxemail
            // 
            textBoxemail.Location = new Point(390, 385);
            textBoxemail.Name = "textBoxemail";
            textBoxemail.Size = new Size(258, 34);
            textBoxemail.TabIndex = 14;
            textBoxemail.TextChanged += textBoxemail_TextChanged_1;
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.BackColor = Color.Transparent;
            label5.Font = new Font("Segoe UI", 7F);
            label5.ForeColor = Color.White;
            label5.Location = new Point(516, 247);
            label5.Name = "label5";
            label5.Size = new Size(104, 19);
            label5.TabIndex = 10;
            label5.Text = "Show password";
            // 
            // checkBox3
            // 
            checkBox3.AutoSize = true;
            checkBox3.BackColor = Color.Transparent;
            checkBox3.Location = new Point(626, 245);
            checkBox3.Name = "checkBox3";
            checkBox3.Size = new Size(22, 21);
            checkBox3.TabIndex = 9;
            checkBox3.UseVisualStyleBackColor = false;
            checkBox3.CheckedChanged += checkBox3_CheckedChanged_1;
            // 
            // Signupbutton
            // 
            Signupbutton.BackColor = Color.WhiteSmoke;
            Signupbutton.Font = new Font("Segoe UI Black", 11F, FontStyle.Bold);
            Signupbutton.ForeColor = Color.Black;
            Signupbutton.Location = new Point(500, 556);
            Signupbutton.Name = "Signupbutton";
            Signupbutton.Size = new Size(131, 42);
            Signupbutton.TabIndex = 8;
            Signupbutton.Text = "Sign up";
            Signupbutton.UseVisualStyleBackColor = false;
            Signupbutton.Click += button2_Click;
            // 
            // button1
            // 
            button1.AutoSizeMode = AutoSizeMode.GrowAndShrink;
            button1.BackColor = Color.GhostWhite;
            button1.Font = new Font("Segoe UI Black", 11F, FontStyle.Bold);
            button1.ForeColor = Color.Black;
            button1.Location = new Point(255, 556);
            button1.Name = "button1";
            button1.Size = new Size(131, 42);
            button1.TabIndex = 7;
            button1.Text = "Back";
            button1.UseVisualStyleBackColor = false;
            button1.Click += button1_Click;
            // 
            // checkBox2
            // 
            checkBox2.AutoSize = true;
            checkBox2.BackColor = Color.Transparent;
            checkBox2.ForeColor = Color.White;
            checkBox2.Location = new Point(116, 335);
            checkBox2.Name = "checkBox2";
            checkBox2.Size = new Size(61, 32);
            checkBox2.TabIndex = 6;
            checkBox2.Text = "no";
            checkBox2.UseVisualStyleBackColor = false;
            checkBox2.CheckedChanged += checkBox2_CheckedChanged_1;
            // 
            // checkBox1
            // 
            checkBox1.AutoSize = true;
            checkBox1.BackColor = Color.Transparent;
            checkBox1.ForeColor = Color.White;
            checkBox1.Location = new Point(44, 335);
            checkBox1.Name = "checkBox1";
            checkBox1.Size = new Size(66, 32);
            checkBox1.TabIndex = 5;
            checkBox1.Text = "yes";
            checkBox1.UseVisualStyleBackColor = false;
            checkBox1.CheckedChanged += checkBox1_CheckedChanged_1;
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.BackColor = Color.Transparent;
            label4.Font = new Font("Segoe UI", 10F);
            label4.ForeColor = Color.White;
            label4.Location = new Point(22, 304);
            label4.Name = "label4";
            label4.Size = new Size(169, 28);
            label4.TabIndex = 4;
            label4.Text = "Are you a human?";
            // 
            // PasswordtextBox
            // 
            PasswordtextBox.Location = new Point(390, 205);
            PasswordtextBox.Name = "PasswordtextBox";
            PasswordtextBox.Size = new Size(258, 34);
            PasswordtextBox.TabIndex = 3;
            PasswordtextBox.UseSystemPasswordChar = true;
            // 
            // UsernametextBox
            // 
            UsernametextBox.Location = new Point(390, 128);
            UsernametextBox.Name = "UsernametextBox";
            UsernametextBox.Size = new Size(258, 34);
            UsernametextBox.TabIndex = 1;
            UsernametextBox.TextChanged += UsernametextBox_TextChanged;
            // 
            // showPasswordButton
            // 
            showPasswordButton.Location = new Point(287, 115);
            showPasswordButton.Name = "showPasswordButton";
            showPasswordButton.Size = new Size(36, 31);
            showPasswordButton.TabIndex = 4;
            showPasswordButton.Text = "Show";
            showPasswordButton.UseVisualStyleBackColor = true;
            // 
            // Form2
            // 
            AutoScaleDimensions = new SizeF(10F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.Black;
            ClientSize = new Size(689, 615);
            ControlBox = false;
            Controls.Add(panel2);
            Controls.Add(panel1);
            Name = "Form2";
            panel2.ResumeLayout(false);
            panel2.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private Panel panel1;
        private Panel panel2;
        private TextBox UsernametextBox;
        private TextBox PasswordtextBox;
        private Button showPasswordButton;
        private CheckBox checkBox1;
        private Label label4;
        private Button Signupbutton;
        private Button button1;
        private CheckBox checkBox2;
        private CheckBox checkBox3;
        private Label label5;
        private TextBox textBoxemail;
        private TextBox textBoxfullname;
        private TextBox textBoxphone;
        private Label label8;
        private PictureBox pictureBox1;
        private Button button2;
        private Button button3;
    }
}
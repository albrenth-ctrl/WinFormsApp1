namespace WinFormsApp1
{
    partial class Profilepage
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Profilepage));
            textBoxphone = new TextBox();
            UsernametextBox = new TextBox();
            PasswordtextBox = new TextBox();
            checkBox3 = new CheckBox();
            textBoxemail = new TextBox();
            textBoxfullname = new TextBox();
            label1 = new Label();
            buttonundo = new Button();
            buttonsave = new Button();
            button3 = new Button();
            button4 = new Button();
            pictureBox1 = new PictureBox();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).BeginInit();
            SuspendLayout();
            // 
            // textBoxphone
            // 
            textBoxphone.Font = new Font("Segoe UI", 11F);
            textBoxphone.Location = new Point(406, 488);
            textBoxphone.Name = "textBoxphone";
            textBoxphone.Size = new Size(285, 37);
            textBoxphone.TabIndex = 29;
            textBoxphone.TextChanged += textBoxphone_TextChanged;
            // 
            // UsernametextBox
            // 
            UsernametextBox.Font = new Font("Segoe UI", 11F);
            UsernametextBox.Location = new Point(406, 243);
            UsernametextBox.Name = "UsernametextBox";
            UsernametextBox.Size = new Size(285, 37);
            UsernametextBox.TabIndex = 18;
            UsernametextBox.TextChanged += UsernametextBox_TextChanged;
            // 
            // PasswordtextBox
            // 
            PasswordtextBox.Font = new Font("Segoe UI", 11F);
            PasswordtextBox.Location = new Point(406, 302);
            PasswordtextBox.Name = "PasswordtextBox";
            PasswordtextBox.Size = new Size(285, 37);
            PasswordtextBox.TabIndex = 20;
            PasswordtextBox.UseSystemPasswordChar = true;
            PasswordtextBox.TextChanged += PasswordtextBox_TextChanged;
            // 
            // checkBox3
            // 
            checkBox3.AutoSize = true;
            checkBox3.BackColor = Color.Transparent;
            checkBox3.Location = new Point(669, 345);
            checkBox3.Name = "checkBox3";
            checkBox3.Size = new Size(22, 21);
            checkBox3.TabIndex = 22;
            checkBox3.UseVisualStyleBackColor = false;
            checkBox3.CheckedChanged += checkBox3_CheckedChanged;
            // 
            // textBoxemail
            // 
            textBoxemail.Font = new Font("Segoe UI", 11F);
            textBoxemail.Location = new Point(406, 431);
            textBoxemail.Name = "textBoxemail";
            textBoxemail.Size = new Size(285, 37);
            textBoxemail.TabIndex = 27;
            textBoxemail.TextChanged += textBoxemail_TextChanged;
            // 
            // textBoxfullname
            // 
            textBoxfullname.Font = new Font("Segoe UI", 11F);
            textBoxfullname.Location = new Point(406, 372);
            textBoxfullname.Name = "textBoxfullname";
            textBoxfullname.Size = new Size(285, 37);
            textBoxfullname.TabIndex = 28;
            textBoxfullname.TextChanged += textBoxfullname_TextChanged;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.BackColor = Color.Transparent;
            label1.Font = new Font("Segoe UI", 8F);
            label1.ForeColor = Color.Black;
            label1.Location = new Point(543, 342);
            label1.Name = "label1";
            label1.Size = new Size(120, 21);
            label1.TabIndex = 30;
            label1.Text = "Show password";
            // 
            // buttonundo
            // 
            buttonundo.BackgroundImage = (Image)resources.GetObject("buttonundo.BackgroundImage");
            buttonundo.BackgroundImageLayout = ImageLayout.Stretch;
            buttonundo.Location = new Point(379, 542);
            buttonundo.Name = "buttonundo";
            buttonundo.Size = new Size(65, 57);
            buttonundo.TabIndex = 31;
            buttonundo.UseVisualStyleBackColor = true;
            buttonundo.TextChanged += buttonundo_Click;
            buttonundo.Click += buttonundo_Click;
            // 
            // buttonsave
            // 
            buttonsave.BackgroundImage = (Image)resources.GetObject("buttonsave.BackgroundImage");
            buttonsave.BackgroundImageLayout = ImageLayout.Stretch;
            buttonsave.Location = new Point(669, 542);
            buttonsave.Name = "buttonsave";
            buttonsave.Size = new Size(65, 57);
            buttonsave.TabIndex = 32;
            buttonsave.UseVisualStyleBackColor = true;
            buttonsave.TextChanged += buttonsave_Click;
            buttonsave.Click += button2_Click;
            // 
            // button3
            // 
            button3.BackgroundImage = (Image)resources.GetObject("button3.BackgroundImage");
            button3.BackgroundImageLayout = ImageLayout.Stretch;
            button3.Location = new Point(75, 220);
            button3.Name = "button3";
            button3.Size = new Size(54, 34);
            button3.TabIndex = 33;
            button3.UseVisualStyleBackColor = true;
            button3.Click += button3_Click;
            // 
            // button4
            // 
            button4.BackgroundImage = (Image)resources.GetObject("button4.BackgroundImage");
            button4.BackgroundImageLayout = ImageLayout.Stretch;
            button4.Location = new Point(216, 220);
            button4.Name = "button4";
            button4.Size = new Size(54, 34);
            button4.TabIndex = 34;
            button4.UseVisualStyleBackColor = true;
            button4.Click += button4_Click;
            // 
            // pictureBox1
            // 
            pictureBox1.BackColor = Color.FromArgb(0, 0, 64);
            pictureBox1.Location = new Point(65, 36);
            pictureBox1.Name = "pictureBox1";
            pictureBox1.Size = new Size(227, 178);
            pictureBox1.TabIndex = 35;
            pictureBox1.TabStop = false;
            pictureBox1.Click += pictureBox1_Click;
            // 
            // Profilepage
            // 
            AutoScaleDimensions = new SizeF(10F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            BackgroundImage = (Image)resources.GetObject("$this.BackgroundImage");
            BackgroundImageLayout = ImageLayout.Stretch;
            ClientSize = new Size(982, 593);
            ControlBox = false;
            Controls.Add(pictureBox1);
            Controls.Add(button4);
            Controls.Add(button3);
            Controls.Add(buttonsave);
            Controls.Add(buttonundo);
            Controls.Add(label1);
            Controls.Add(textBoxphone);
            Controls.Add(textBoxfullname);
            Controls.Add(textBoxemail);
            Controls.Add(checkBox3);
            Controls.Add(PasswordtextBox);
            Controls.Add(UsernametextBox);
            DoubleBuffered = true;
            Name = "Profilepage";
            Load += Profilepage_Load;
            ((System.ComponentModel.ISupportInitialize)pictureBox1).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private TextBox textBoxphone;
        private TextBox UsernametextBox;
        private TextBox PasswordtextBox;
        private CheckBox checkBox3;
        private TextBox textBoxemail;
        private TextBox textBoxfullname;
        private Label label1;
        private Button buttonundo;
        private Button buttonsave;
        private Button button3;
        private Button button4;
        private PictureBox pictureBox1;
    }
}
namespace WinFormsApp1
{
    partial class Form3
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Form3));
            label1 = new Label();
            panel2 = new Panel();
            button4 = new Button();
            button3 = new Button();
            button2 = new Button();
            button1 = new Button();
            panel3 = new Panel();
            panel1 = new Panel();
            panel4 = new Panel();
            panel5 = new Panel();
            panel6 = new Panel();
            panel7 = new Panel();
            label2 = new Label();
            button5 = new Button();
            button6 = new Button();
            panel8 = new Panel();
            SuspendLayout();
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.BackColor = Color.Transparent;
            label1.Font = new Font("Segoe UI Black", 17F, FontStyle.Bold);
            label1.ForeColor = SystemColors.ActiveCaptionText;
            label1.Location = new Point(104, 24);
            label1.Name = "label1";
            label1.Size = new Size(115, 46);
            label1.TabIndex = 0;
            label1.Text = "Menu";
            label1.Click += label1_Click;
            // 
            // panel2
            // 
            panel2.BackColor = Color.Transparent;
            panel2.BackgroundImage = (Image)resources.GetObject("panel2.BackgroundImage");
            panel2.BackgroundImageLayout = ImageLayout.Stretch;
            panel2.Location = new Point(22, 100);
            panel2.Name = "panel2";
            panel2.Size = new Size(60, 68);
            panel2.TabIndex = 1;
            // 
            // button4
            // 
            button4.Font = new Font("Segoe UI Black", 12F, FontStyle.Bold);
            button4.Location = new Point(82, 298);
            button4.Name = "button4";
            button4.Size = new Size(163, 51);
            button4.TabIndex = 3;
            button4.Text = "History";
            button4.UseVisualStyleBackColor = true;
            button4.Click += button4_Click;
            // 
            // button3
            // 
            button3.Font = new Font("Segoe UI Black", 12F, FontStyle.Bold);
            button3.Location = new Point(82, 670);
            button3.Name = "button3";
            button3.Size = new Size(163, 51);
            button3.TabIndex = 2;
            button3.Text = "log out";
            button3.UseVisualStyleBackColor = true;
            button3.Click += button3_Click;
            // 
            // button2
            // 
            button2.Font = new Font("Segoe UI Black", 12F, FontStyle.Bold);
            button2.Location = new Point(82, 209);
            button2.Name = "button2";
            button2.Size = new Size(163, 51);
            button2.TabIndex = 1;
            button2.Text = "Admin";
            button2.UseVisualStyleBackColor = true;
            button2.Click += button2_Click;
            // 
            // button1
            // 
            button1.Font = new Font("Segoe UI Black", 12F, FontStyle.Bold);
            button1.Location = new Point(82, 116);
            button1.Name = "button1";
            button1.Size = new Size(163, 52);
            button1.TabIndex = 0;
            button1.Text = "Reservation";
            button1.UseVisualStyleBackColor = true;
            button1.Click += label1_Click;
            // 
            // panel3
            // 
            panel3.BackColor = Color.Transparent;
            panel3.Location = new Point(307, 116);
            panel3.Name = "panel3";
            panel3.Size = new Size(1004, 615);
            panel3.TabIndex = 2;
            panel3.Paint += panel3_Paint;
            // 
            // panel1
            // 
            panel1.BackColor = Color.Transparent;
            panel1.BackgroundImage = (Image)resources.GetObject("panel1.BackgroundImage");
            panel1.BackgroundImageLayout = ImageLayout.Stretch;
            panel1.Location = new Point(44, 27);
            panel1.Name = "panel1";
            panel1.Size = new Size(54, 43);
            panel1.TabIndex = 3;
            // 
            // panel4
            // 
            panel4.BackColor = Color.Transparent;
            panel4.BackgroundImage = (Image)resources.GetObject("panel4.BackgroundImage");
            panel4.BackgroundImageLayout = ImageLayout.Stretch;
            panel4.Location = new Point(22, 194);
            panel4.Name = "panel4";
            panel4.Size = new Size(60, 66);
            panel4.TabIndex = 4;
            // 
            // panel5
            // 
            panel5.BackColor = Color.Transparent;
            panel5.BackgroundImage = (Image)resources.GetObject("panel5.BackgroundImage");
            panel5.BackgroundImageLayout = ImageLayout.Stretch;
            panel5.Location = new Point(22, 283);
            panel5.Name = "panel5";
            panel5.Size = new Size(60, 66);
            panel5.TabIndex = 2;
            // 
            // panel6
            // 
            panel6.BackColor = Color.Transparent;
            panel6.BackgroundImage = (Image)resources.GetObject("panel6.BackgroundImage");
            panel6.BackgroundImageLayout = ImageLayout.Stretch;
            panel6.Location = new Point(28, 369);
            panel6.Name = "panel6";
            panel6.Size = new Size(54, 66);
            panel6.TabIndex = 2;
            // 
            // panel7
            // 
            panel7.BackColor = Color.Transparent;
            panel7.BackgroundImage = (Image)resources.GetObject("panel7.BackgroundImage");
            panel7.BackgroundImageLayout = ImageLayout.Stretch;
            panel7.Location = new Point(-6, 638);
            panel7.Name = "panel7";
            panel7.Size = new Size(88, 93);
            panel7.TabIndex = 2;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.BackColor = Color.Transparent;
            label2.Font = new Font("Gill Sans Ultra Bold", 22F, FontStyle.Italic);
            label2.Location = new Point(648, 18);
            label2.Name = "label2";
            label2.Size = new Size(321, 61);
            label2.TabIndex = 5;
            label2.Text = "Dashboard";
            // 
            // button5
            // 
            button5.Font = new Font("Segoe UI Black", 12F, FontStyle.Bold);
            button5.Location = new Point(82, 384);
            button5.Name = "button5";
            button5.Size = new Size(163, 51);
            button5.TabIndex = 0;
            button5.Text = "Profile";
            button5.UseVisualStyleBackColor = true;
            button5.Click += button5_Click;
            // 
            // button6
            // 
            button6.Font = new Font("Segoe UI Black", 12F, FontStyle.Bold);
            button6.Location = new Point(82, 483);
            button6.Name = "button6";
            button6.Size = new Size(163, 51);
            button6.TabIndex = 6;
            button6.Text = "Statistics";
            button6.UseVisualStyleBackColor = true;
            button6.Click += button6_Click;
            // 
            // panel8
            // 
            panel8.BackColor = Color.Transparent;
            panel8.BackgroundImage = (Image)resources.GetObject("panel8.BackgroundImage");
            panel8.BackgroundImageLayout = ImageLayout.Stretch;
            panel8.Location = new Point(28, 462);
            panel8.Name = "panel8";
            panel8.Size = new Size(54, 83);
            panel8.TabIndex = 7;
            // 
            // Form3
            // 
            AutoScaleDimensions = new SizeF(10F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = SystemColors.Desktop;
            BackgroundImage = (Image)resources.GetObject("$this.BackgroundImage");
            BackgroundImageLayout = ImageLayout.Stretch;
            ClientSize = new Size(1336, 753);
            ControlBox = false;
            Controls.Add(panel8);
            Controls.Add(button6);
            Controls.Add(button5);
            Controls.Add(button3);
            Controls.Add(button4);
            Controls.Add(panel5);
            Controls.Add(button2);
            Controls.Add(panel6);
            Controls.Add(label2);
            Controls.Add(panel7);
            Controls.Add(panel4);
            Controls.Add(label1);
            Controls.Add(panel1);
            Controls.Add(button1);
            Controls.Add(panel3);
            Controls.Add(panel2);
            DoubleBuffered = true;
            FormBorderStyle = FormBorderStyle.Fixed3D;
            Name = "Form3";
            Load += Form3_Load;
            ResumeLayout(false);
            PerformLayout();
        }

        private Label label1;
        private Panel panel2;
        private Button button1;
        private Button button2;
        private Button button3;
        private Panel panel3;
        private Button button4;
        private Panel panel1;
        private Panel panel4;
        private Panel panel5;
        private Panel panel6;
        private Panel panel7;
        private Label label2;
        private Button button5;
        private Button button6;
        private Panel panel8;
    }
}
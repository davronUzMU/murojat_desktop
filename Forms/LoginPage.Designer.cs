namespace murojat_application.Forms
{
    partial class LoginPage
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(LoginPage));
            panel1 = new Panel();
            button1 = new Button();
            label1 = new Label();
            pictureBox2 = new PictureBox();
            pictureBox1 = new PictureBox();
            login_button = new Button();
            usenameOrFullnameTextBox = new TextBox();
            passwortTextBox = new TextBox();
            label2 = new Label();
            label3 = new Label();
            panel1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBox2).BeginInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).BeginInit();
            SuspendLayout();
            // 
            // panel1
            // 
            panel1.BackColor = Color.FromArgb(50, 50, 152);
            panel1.Controls.Add(button1);
            panel1.Controls.Add(label1);
            panel1.Controls.Add(pictureBox2);
            panel1.Dock = DockStyle.Left;
            panel1.Location = new Point(0, 0);
            panel1.Name = "panel1";
            panel1.Size = new Size(282, 508);
            panel1.TabIndex = 0;
            // 
            // button1
            // 
            button1.Font = new Font("Segoe UI Variable Display Semib", 14F, FontStyle.Bold);
            button1.ForeColor = Color.FromArgb(50, 50, 152);
            button1.Location = new Point(82, 401);
            button1.Name = "button1";
            button1.Size = new Size(97, 50);
            button1.TabIndex = 2;
            button1.Text = "Chiqish";
            button1.UseVisualStyleBackColor = true;
            button1.Click += button1_Click;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI Variable Text", 18F, FontStyle.Bold);
            label1.ForeColor = Color.FromArgb(192, 255, 255);
            label1.Location = new Point(92, 240);
            label1.Name = "label1";
            label1.Size = new Size(78, 32);
            label1.TabIndex = 1;
            label1.Text = "Login";
            // 
            // pictureBox2
            // 
            pictureBox2.Image = Properties.Resources.simple_icons__phpmyadmin;
            pictureBox2.Location = new Point(45, 101);
            pictureBox2.Name = "pictureBox2";
            pictureBox2.Size = new Size(185, 152);
            pictureBox2.SizeMode = PictureBoxSizeMode.Zoom;
            pictureBox2.TabIndex = 0;
            pictureBox2.TabStop = false;
            // 
            // pictureBox1
            // 
            pictureBox1.Image = Properties.Resources.streamline_freehand_color__login_logout_key;
            pictureBox1.Location = new Point(461, 30);
            pictureBox1.Name = "pictureBox1";
            pictureBox1.Size = new Size(143, 102);
            pictureBox1.SizeMode = PictureBoxSizeMode.Zoom;
            pictureBox1.TabIndex = 1;
            pictureBox1.TabStop = false;
            // 
            // login_button
            // 
            login_button.Font = new Font("Yu Gothic Medium", 14F, FontStyle.Bold);
            login_button.ForeColor = Color.Blue;
            login_button.Location = new Point(653, 441);
            login_button.Name = "login_button";
            login_button.Size = new Size(108, 44);
            login_button.TabIndex = 2;
            login_button.Text = "Kirish";
            login_button.UseVisualStyleBackColor = true;
            login_button.Click += login_button_Click;
            // 
            // usenameOrFullnameTextBox
            // 
            usenameOrFullnameTextBox.Location = new Point(418, 206);
            usenameOrFullnameTextBox.Multiline = true;
            usenameOrFullnameTextBox.Name = "usenameOrFullnameTextBox";
            usenameOrFullnameTextBox.Size = new Size(281, 34);
            usenameOrFullnameTextBox.TabIndex = 3;
            usenameOrFullnameTextBox.TextChanged += usenameOrFullnameTextBox_TextChanged;
            // 
            // passwortTextBox
            // 
            passwortTextBox.Location = new Point(418, 269);
            passwortTextBox.Multiline = true;
            passwortTextBox.Name = "passwortTextBox";
            passwortTextBox.Size = new Size(343, 44);
            passwortTextBox.TabIndex = 4;
            passwortTextBox.TextChanged += passwortTextBox_TextChanged;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Sitka Banner Semibold", 14F, FontStyle.Bold);
            label2.ForeColor = Color.Blue;
            label2.Location = new Point(320, 208);
            label2.Name = "label2";
            label2.Size = new Size(48, 28);
            label2.TabIndex = 5;
            label2.Text = "F.I.O";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Font = new Font("Segoe UI Emoji", 14F);
            label3.ForeColor = Color.Blue;
            label3.Location = new Point(317, 278);
            label3.Name = "label3";
            label3.Size = new Size(92, 26);
            label3.TabIndex = 6;
            label3.Text = "Password";
            // 
            // LoginPage
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(783, 508);
            Controls.Add(label3);
            Controls.Add(label2);
            Controls.Add(passwortTextBox);
            Controls.Add(usenameOrFullnameTextBox);
            Controls.Add(login_button);
            Controls.Add(pictureBox1);
            Controls.Add(panel1);
            Icon = (Icon)resources.GetObject("$this.Icon");
            Name = "LoginPage";
            Text = "LoginPage";
            panel1.ResumeLayout(false);
            panel1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBox2).EndInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Panel panel1;
        private PictureBox pictureBox1;
        private PictureBox pictureBox2;
        private Button button1;
        private Label label1;
        private Button login_button;
        private TextBox usenameOrFullnameTextBox;
        private TextBox passwortTextBox;
        private Label label2;
        private Label label3;
    }
}
namespace murojat_application.Forms
{
    partial class GenerateKeyPage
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(GenerateKeyPage));
            regionShow = new ComboBox();
            GeneratorKey = new Button();
            KeyTextCode = new TextBox();
            button2 = new Button();
            pictureBox1 = new PictureBox();
            button1 = new Button();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).BeginInit();
            SuspendLayout();
            // 
            // regionShow
            // 
            regionShow.DropDownStyle = ComboBoxStyle.DropDownList;
            regionShow.FormattingEnabled = true;
            regionShow.Location = new Point(103, 279);
            regionShow.Name = "regionShow";
            regionShow.Size = new Size(330, 23);
            regionShow.TabIndex = 0;
            regionShow.SelectedIndexChanged += regionShow_SelectedIndexChanged;
            // 
            // GeneratorKey
            // 
            GeneratorKey.Font = new Font("Segoe UI Semibold", 14F);
            GeneratorKey.ForeColor = Color.Blue;
            GeneratorKey.Location = new Point(222, 389);
            GeneratorKey.Name = "GeneratorKey";
            GeneratorKey.Size = new Size(211, 36);
            GeneratorKey.TabIndex = 1;
            GeneratorKey.Text = "Kod generatsiya qilish";
            GeneratorKey.UseVisualStyleBackColor = true;
            GeneratorKey.Click += GeneratorKey_Click;
            // 
            // KeyTextCode
            // 
            KeyTextCode.Location = new Point(103, 480);
            KeyTextCode.Multiline = true;
            KeyTextCode.Name = "KeyTextCode";
            KeyTextCode.Size = new Size(330, 82);
            KeyTextCode.TabIndex = 2;
            KeyTextCode.TextChanged += KeyTextCode_TextChanged;
            // 
            // button2
            // 
            button2.Font = new Font("Segoe UI Semibold", 14F);
            button2.ForeColor = Color.Blue;
            button2.Location = new Point(103, 389);
            button2.Name = "button2";
            button2.Size = new Size(85, 36);
            button2.TabIndex = 3;
            button2.Text = "Chiqish";
            button2.UseVisualStyleBackColor = true;
            button2.Click += button2_Click;
            // 
            // pictureBox1
            // 
            pictureBox1.Image = Properties.Resources.fluent_color__person_key_20;
            pictureBox1.Location = new Point(188, 90);
            pictureBox1.Name = "pictureBox1";
            pictureBox1.Size = new Size(171, 146);
            pictureBox1.SizeMode = PictureBoxSizeMode.Zoom;
            pictureBox1.TabIndex = 4;
            pictureBox1.TabStop = false;
            // 
            // button1
            // 
            button1.Font = new Font("Segoe UI Semibold", 12F);
            button1.ForeColor = Color.Blue;
            button1.Location = new Point(243, 622);
            button1.Name = "button1";
            button1.Size = new Size(190, 36);
            button1.TabIndex = 5;
            button1.Text = "Hamma kalitlarni ko'rish";
            button1.UseVisualStyleBackColor = true;
            button1.Click += button1_Click;
            // 
            // GenerateKeyPage
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(50, 50, 152);
            ClientSize = new Size(554, 670);
            Controls.Add(button1);
            Controls.Add(pictureBox1);
            Controls.Add(button2);
            Controls.Add(KeyTextCode);
            Controls.Add(GeneratorKey);
            Controls.Add(regionShow);
            Icon = (Icon)resources.GetObject("$this.Icon");
            Name = "GenerateKeyPage";
            Text = "GenerateKeyPage";
            Load += GenerateKeyPage_Load;
            ((System.ComponentModel.ISupportInitialize)pictureBox1).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private ComboBox regionShow;
        private Button GeneratorKey;
        private TextBox KeyTextCode;
        private Button button2;
        private PictureBox pictureBox1;
        private Button button1;
    }
}
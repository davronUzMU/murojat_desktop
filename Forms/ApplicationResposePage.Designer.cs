namespace murojat_application.Forms
{
    partial class ApplicationResposePage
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(ApplicationResposePage));
            label1 = new Label();
            buttonOut = new Button();
            pictureBox1 = new PictureBox();
            AppResposeData = new TextBox();
            add = new Button();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).BeginInit();
            SuspendLayout();
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI Semibold", 20F);
            label1.ForeColor = Color.FromArgb(192, 192, 255);
            label1.Location = new Point(244, 56);
            label1.Name = "label1";
            label1.Size = new Size(382, 37);
            label1.TabIndex = 0;
            label1.Text = "Murojatga javob berish paneli";
            // 
            // buttonOut
            // 
            buttonOut.Font = new Font("Segoe UI", 18F);
            buttonOut.ForeColor = Color.Blue;
            buttonOut.Location = new Point(706, 47);
            buttonOut.Name = "buttonOut";
            buttonOut.Size = new Size(130, 46);
            buttonOut.TabIndex = 1;
            buttonOut.Text = "Kirish";
            buttonOut.UseVisualStyleBackColor = true;
            buttonOut.Click += buttonOut_Click;
            // 
            // pictureBox1
            // 
            pictureBox1.Image = Properties.Resources.application_respose_001;
            pictureBox1.Location = new Point(12, 18);
            pictureBox1.Name = "pictureBox1";
            pictureBox1.Size = new Size(134, 75);
            pictureBox1.SizeMode = PictureBoxSizeMode.Zoom;
            pictureBox1.TabIndex = 2;
            pictureBox1.TabStop = false;
            // 
            // AppResposeData
            // 
            AppResposeData.Location = new Point(24, 376);
            AppResposeData.Multiline = true;
            AppResposeData.Name = "AppResposeData";
            AppResposeData.Size = new Size(812, 153);
            AppResposeData.TabIndex = 3;
            AppResposeData.TextChanged += AppResposeData_TextChanged;
            // 
            // add
            // 
            add.Font = new Font("Segoe UI Variable Display Semib", 14F);
            add.ForeColor = Color.Blue;
            add.Location = new Point(722, 563);
            add.Name = "add";
            add.Size = new Size(114, 46);
            add.TabIndex = 4;
            add.Text = "Saqlash";
            add.UseVisualStyleBackColor = true;
            add.Click += add_Click;
            // 
            // ApplicationResposePage
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(50, 50, 152);
            ClientSize = new Size(885, 621);
            Controls.Add(add);
            Controls.Add(AppResposeData);
            Controls.Add(pictureBox1);
            Controls.Add(buttonOut);
            Controls.Add(label1);
            Icon = (Icon)resources.GetObject("$this.Icon");
            Name = "ApplicationResposePage";
            Text = "ApplicationResposePage";
            Load += ApplicationResposePage_Load;
            ((System.ComponentModel.ISupportInitialize)pictureBox1).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label1;
        private Button buttonOut;
        private PictureBox pictureBox1;
        private TextBox AppResposeData;
        private Button add;
    }
}
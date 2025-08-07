namespace murojat_application.Forms
{
    partial class SuperAdminPage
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(SuperAdminPage));
            panel1 = new Panel();
            label1 = new Label();
            pictureBox1 = new PictureBox();
            GenerateKeyB = new Button();
            AllDataControl = new DataGridView();
            excelsConvertion = new Button();
            panel1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).BeginInit();
            ((System.ComponentModel.ISupportInitialize)AllDataControl).BeginInit();
            SuspendLayout();
            // 
            // panel1
            // 
            panel1.BackColor = Color.Navy;
            panel1.Controls.Add(label1);
            panel1.Controls.Add(pictureBox1);
            panel1.Controls.Add(GenerateKeyB);
            panel1.Dock = DockStyle.Top;
            panel1.Location = new Point(0, 0);
            panel1.Name = "panel1";
            panel1.Size = new Size(1194, 110);
            panel1.TabIndex = 0;
            panel1.Paint += panel1_Paint;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI Semibold", 24F);
            label1.ForeColor = Color.FromArgb(192, 192, 255);
            label1.Location = new Point(440, 29);
            label1.Name = "label1";
            label1.Size = new Size(279, 45);
            label1.TabIndex = 2;
            label1.Text = "Boshqaruv bo'limi";
            // 
            // pictureBox1
            // 
            pictureBox1.Image = Properties.Resources.people_applications;
            pictureBox1.Location = new Point(24, 12);
            pictureBox1.Name = "pictureBox1";
            pictureBox1.Size = new Size(89, 85);
            pictureBox1.SizeMode = PictureBoxSizeMode.Zoom;
            pictureBox1.TabIndex = 1;
            pictureBox1.TabStop = false;
            // 
            // GenerateKeyB
            // 
            GenerateKeyB.Font = new Font("Segoe UI Semibold", 12F);
            GenerateKeyB.ForeColor = Color.Blue;
            GenerateKeyB.Location = new Point(947, 29);
            GenerateKeyB.Name = "GenerateKeyB";
            GenerateKeyB.Size = new Size(213, 43);
            GenerateKeyB.TabIndex = 0;
            GenerateKeyB.Text = "Admin uchun kod yaratish";
            GenerateKeyB.UseVisualStyleBackColor = true;
            GenerateKeyB.Click += GenerateKeyB_Click;
            // 
            // AllDataControl
            // 
            AllDataControl.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            AllDataControl.Location = new Point(51, 141);
            AllDataControl.Name = "AllDataControl";
            AllDataControl.Size = new Size(1109, 493);
            AllDataControl.TabIndex = 1;
            AllDataControl.CellContentClick += AllDataControl_CellContentClick;
            // 
            // excelsConvertion
            // 
            excelsConvertion.Font = new Font("Segoe UI Variable Text Semibold", 14F);
            excelsConvertion.ForeColor = Color.Blue;
            excelsConvertion.Location = new Point(1001, 644);
            excelsConvertion.Name = "excelsConvertion";
            excelsConvertion.Size = new Size(159, 42);
            excelsConvertion.TabIndex = 2;
            excelsConvertion.Text = "Export to Excel";
            excelsConvertion.UseVisualStyleBackColor = true;
            excelsConvertion.Click += excelsConvertion_Click;
            // 
            // SuperAdminPage
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(50, 50, 152);
            ClientSize = new Size(1194, 698);
            Controls.Add(excelsConvertion);
            Controls.Add(AllDataControl);
            Controls.Add(panel1);
            Icon = (Icon)resources.GetObject("$this.Icon");
            Name = "SuperAdminPage";
            Text = "SuperAdminPage";
            Load += SuperAdminPage_Load;
            panel1.ResumeLayout(false);
            panel1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).EndInit();
            ((System.ComponentModel.ISupportInitialize)AllDataControl).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private Panel panel1;
        private Button GenerateKeyB;
        private PictureBox pictureBox1;
        private Label label1;
        private DataGridView AllDataControl;
        private Button excelsConvertion;
    }
}
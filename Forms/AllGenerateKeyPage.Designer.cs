namespace murojat_application.Forms
{
    partial class AllGenerateKeyPage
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
            components = new System.ComponentModel.Container();
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(AllGenerateKeyPage));
            label1 = new Label();
            btnBack = new Button();
            btnExport = new Button();
            dataShows = new DataGridView();
            adminCodeLogBindingSource = new BindingSource(components);
            ((System.ComponentModel.ISupportInitialize)dataShows).BeginInit();
            ((System.ComponentModel.ISupportInitialize)adminCodeLogBindingSource).BeginInit();
            SuspendLayout();
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI Semibold", 18F);
            label1.ForeColor = Color.FromArgb(192, 192, 255);
            label1.Location = new Point(81, 49);
            label1.Name = "label1";
            label1.Size = new Size(617, 32);
            label1.TabIndex = 0;
            label1.Text = "Adminlar uchun hamma kodlar ro'yxati (Aktin/NoAktiv)";
            // 
            // btnBack
            // 
            btnBack.Font = new Font("Segoe UI Semilight", 12F, FontStyle.Bold);
            btnBack.ForeColor = Color.Blue;
            btnBack.Location = new Point(724, 49);
            btnBack.Name = "btnBack";
            btnBack.Size = new Size(104, 36);
            btnBack.TabIndex = 2;
            btnBack.Text = "Chiqish";
            btnBack.UseVisualStyleBackColor = true;
            btnBack.Click += btnBack_Click;
            // 
            // btnExport
            // 
            btnExport.Font = new Font("Segoe UI", 12F);
            btnExport.ForeColor = Color.Blue;
            btnExport.Location = new Point(623, 646);
            btnExport.Name = "btnExport";
            btnExport.Size = new Size(153, 38);
            btnExport.TabIndex = 3;
            btnExport.Text = "Export to Excel";
            btnExport.UseVisualStyleBackColor = true;
            btnExport.Click += btnExport_Click;
            // 
            // dataShows
            // 
            dataShows.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.AllCells;
            dataShows.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataShows.Location = new Point(52, 115);
            dataShows.Name = "dataShows";
            dataShows.Size = new Size(776, 494);
            dataShows.TabIndex = 4;
            dataShows.CellContentClick += dataShows_CellContentClick;
            // 
            // adminCodeLogBindingSource
            // 
            adminCodeLogBindingSource.DataSource = typeof(Models.AdminCodeLog);
            // 
            // AllGenerateKeyPage
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(50, 50, 152);
            ClientSize = new Size(900, 696);
            Controls.Add(dataShows);
            Controls.Add(btnExport);
            Controls.Add(btnBack);
            Controls.Add(label1);
            Icon = (Icon)resources.GetObject("$this.Icon");
            Name = "AllGenerateKeyPage";
            Text = "AllGenerateKeyPage";
            Load += AllGenerateKeyPage_Load_1;
            ((System.ComponentModel.ISupportInitialize)dataShows).EndInit();
            ((System.ComponentModel.ISupportInitialize)adminCodeLogBindingSource).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label1;
        private Button btnBack;
        private Button btnExport;
        private DataGridView dataShows;
        private BindingSource adminCodeLogBindingSource;
    }
}
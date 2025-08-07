using murojat_application.Services;
using OfficeOpenXml;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using LicenseContext = OfficeOpenXml.LicenseContext;



namespace murojat_application.Forms
{
    public partial class SuperAdminPage : Form
    {
        private readonly SuperAdminService _superAdminService;

        private readonly AdminsService _minsService;

        private readonly ApplicationsService _applicationsService;

        private readonly ApplicationResponseService _applicationResponseService;

        public SuperAdminPage(
            SuperAdminService superAdminService,
            AdminsService adminsService,
            ApplicationsService applicationsService,
            ApplicationResponseService applicationResponseService
        )
        {
            ExcelPackage.LicenseContext = LicenseContext.NonCommercial;

            _superAdminService = superAdminService;
            _minsService = adminsService;
            _applicationsService = applicationsService;
            _applicationResponseService = applicationResponseService;
            InitializeComponent();
        }
        private void SuperAdminPage_Load(object sender, EventArgs e)
        {
            LoadApplications();
        }

        private void panel1_Paint(object sender, PaintEventArgs e)
        {

        }

        private void GenerateKeyB_Click(object sender, EventArgs e)
        {
            Hide();
            var GenerateKeyForm = new GenerateKeyPage(
                _superAdminService,
                _minsService,
                _applicationsService,
                _applicationResponseService
                );
            GenerateKeyForm.ShowDialog();
        }

        private void AllDataControl_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0 && AllDataControl.Columns[e.ColumnIndex].Name == "Delete")
            {
                var selectedDistrict = AllDataControl.Rows[e.RowIndex].Cells["District"].Value?.ToString();
                var selectedFullName = AllDataControl.Rows[e.RowIndex].Cells["ApplicantFullName"].Value?.ToString();
                var selectedMessage = AllDataControl.Rows[e.RowIndex].Cells["MessageText"].Value?.ToString();
                var selectedCreatedAt = AllDataControl.Rows[e.RowIndex].Cells["CreatedAt"].Value?.ToString();

                // Asosiy appni aniqlash
                var apps = _applicationsService.GetAll();
                var selectedApp = apps.FirstOrDefault(a =>
                    a.District == selectedDistrict &&
                    a.FullName == selectedFullName &&
                    a.MessageText == selectedMessage &&
                    a.CreatedAt.ToString("yyyy-MM-dd HH:mm") == selectedCreatedAt
                );

                if (selectedApp == null)
                {
                    MessageBox.Show("Murojaat topilmadi.", "Xatolik", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                var confirm = MessageBox.Show("Ushbu murojaatni o‘chirishni istaysizmi?", "Tasdiqlash", MessageBoxButtons.YesNo);
                if (confirm == DialogResult.Yes)
                {
                    // Javobi bo‘lsa, uni ham o‘chir
                    var response = _applicationResponseService
                        .GetAll()
                        .FirstOrDefault(r => r.ApplicationId == selectedApp.Id);

                    if (response != null)
                    {
                        _applicationResponseService.Delete(response.Id);
                    }

                    // Murojaatni o‘chirish
                    _applicationsService.Delete(selectedApp.Id);

                    // Jadvalni yangilash
                    LoadApplications();
                }
            }
        }

        private void excelsConvertion_Click(object sender, EventArgs e)
        {
            ExcelPackage.LicenseContext = LicenseContext.NonCommercial;

            if (AllDataControl.Rows.Count == 0)
            {
                MessageBox.Show("Export qilish uchun ma’lumot topilmadi!", "Xatolik", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            using (var package = new ExcelPackage())
            {
                var worksheet = package.Workbook.Worksheets.Add("Murojaatlar");

                // Sarlavhalar
                worksheet.Cells[1, 1].Value = "Hudud";
                worksheet.Cells[1, 2].Value = "Murojaatchi F.I.O";
                worksheet.Cells[1, 3].Value = "Murojaat matni";
                worksheet.Cells[1, 4].Value = "Murojaat sanasi";
                worksheet.Cells[1, 5].Value = "Javob bergan admin";
                worksheet.Cells[1, 6].Value = "Javob sanasi";

                // Ma'lumotlar
                int row = 2;
                foreach (DataGridViewRow dgvRow in AllDataControl.Rows)
                {
                    if (dgvRow.IsNewRow) continue;

                    worksheet.Cells[row, 1].Value = dgvRow.Cells["District"].Value?.ToString();
                    worksheet.Cells[row, 2].Value = dgvRow.Cells["ApplicantFullName"].Value?.ToString();
                    worksheet.Cells[row, 3].Value = dgvRow.Cells["MessageText"].Value?.ToString();
                    worksheet.Cells[row, 4].Value = dgvRow.Cells["CreatedAt"].Value?.ToString();
                    worksheet.Cells[row, 5].Value = dgvRow.Cells["AdminFullName"].Value?.ToString();
                    worksheet.Cells[row, 6].Value = dgvRow.Cells["ResponseDate"].Value?.ToString();

                    row++;
                }

                worksheet.Cells.AutoFitColumns();

                using (var saveDialog = new SaveFileDialog())
                {
                    saveDialog.Filter = "Excel fayllar (*.xlsx)|*.xlsx";
                    saveDialog.FileName = $"Murojaatlar_{DateTime.Now:yyyyMMdd_HHmm}.xlsx";

                    if (saveDialog.ShowDialog() == DialogResult.OK)
                    {
                        var fileInfo = new FileInfo(saveDialog.FileName);
                        package.SaveAs(fileInfo);
                        MessageBox.Show("Excel fayl muvaffaqiyatli saqlandi!", "✅ OK", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    }
                }
            }
        }

        private void LoadApplications()
        {
            var apps = _applicationsService.GetAll();
            var responses = _applicationResponseService.GetAll();
            var admins = _minsService.GetAllAdmins();

            AllDataControl.Rows.Clear();
            AllDataControl.Columns.Clear();

            // Ustunlar
            AllDataControl.Columns.Add("District", "Hudud");
            AllDataControl.Columns.Add("ApplicantFullName", "Murojaatchi F.I.O");
            AllDataControl.Columns.Add("MessageText", "Murojaat matni");
            AllDataControl.Columns.Add("CreatedAt", "Murojaat sanasi");
            AllDataControl.Columns.Add("AdminFullName", "Javob bergan admin");
            AllDataControl.Columns.Add("ResponseDate", "Javob sanasi");

            // O‘chirish tugmasi
            DataGridViewButtonColumn deleteButton = new DataGridViewButtonColumn();
            deleteButton.Name = "Delete";
            deleteButton.HeaderText = "O‘chirish";
            deleteButton.Text = "🗑";
            deleteButton.UseColumnTextForButtonValue = true;
            AllDataControl.Columns.Add(deleteButton);

            // Qatorlar
            foreach (var app in apps)
            {
                var response = responses.FirstOrDefault(r => r.ApplicationId == app.Id);
                string adminName = "Javob berilmagan";
                string responseDate = "";

                if (response != null)
                {
                    var admin = admins.FirstOrDefault(a => a.Id == response.AdminId);
                    if (admin != null)
                    {
                        adminName = admin.FullName ?? "Noma'lum";
                        responseDate = response.CreatedAt.ToString("yyyy-MM-dd HH:mm");
                    }
                }

                AllDataControl.Rows.Add(
                    app.District,
                    app.FullName, // <<<<< Qo‘shildi: murojaatchi F.I.O
                    app.MessageText,
                    app.CreatedAt.ToString("yyyy-MM-dd HH:mm"),
                    adminName,
                    responseDate
                );
            }

            AllDataControl.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
        }








        private void button1_Click(object sender, EventArgs e)
        { 
        }
    }
}

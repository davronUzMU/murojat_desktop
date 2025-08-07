using murojat_application.Services;
using OfficeOpenXml;
using OfficeOpenXml.Style;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

using LicenseContext = OfficeOpenXml.LicenseContext;


namespace murojat_application.Forms
{
    public partial class AllGenerateKeyPage : Form
    {
        private readonly SuperAdminService _superAdminService;
        private readonly AdminsService _adminsService;
        private readonly ApplicationsService _applicationsService;
        private readonly ApplicationResponseService _applicationResponseService;

        public AllGenerateKeyPage(
        SuperAdminService superAdminService,
        AdminsService adminsService,
        ApplicationsService applicationsService,
        ApplicationResponseService applicationResponseService
    )
        {
            ExcelPackage.LicenseContext = LicenseContext.NonCommercial;

            _superAdminService = superAdminService;
            _adminsService = adminsService;
            _applicationsService = applicationsService;
            _applicationResponseService = applicationResponseService;
            InitializeComponent();
        }


        private void AllGenerateKeyPage_Load(object sender, EventArgs e)
        {
            //LoadCodeList();
        }

        private void LoadCodeList()
        {
            var codes = _superAdminService.GetAllGeneratedCodes();

            var displayList = codes.Select(c => new
            {
                c.Id,
                Tuman = c.District,
                Kod = c.GeneratedCode,
                Yaratilgan_vaqt = c.CreatedAt.ToString("yyyy-MM-dd HH:mm"),
                Holat = c.Used ? "✅" : "❌",
                Foydalanilgan_vaqt = c.UsedAt == null ? "🕵🏼" : c.UsedAt?.ToString("yyyy-MM-dd HH:mm")
            }).ToList();

            dataShows.DataSource = displayList;
            dataShows.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;


            // Ustun nomlarini chiroyli ko‘rsatish (ixtiyoriy)
            dataShows.Columns["Id"].HeaderText = "ID";
            dataShows.Columns["Tuman"].HeaderText = "Tuman";
            dataShows.Columns["Kod"].HeaderText = "Kod";
            dataShows.Columns["Yaratilgan_vaqt"].HeaderText = "Yaratilgan";
            dataShows.Columns["Holat"].HeaderText = "Holat";
            dataShows.Columns["Foydalanilgan_vaqt"].HeaderText = "Foydalanilgan";
        }


        private void btnBack_Click(object sender, EventArgs e)
        {
            Hide();
            var superAdminForm = new SuperAdminPage(
                _superAdminService,
                _adminsService,
                _applicationsService,
                _applicationResponseService
            );
            superAdminForm.ShowDialog();
        }

        private void btnExport_Click(object sender, EventArgs e)
        {
            var codes = _superAdminService.GetAllGeneratedCodes();

            using (var package = new ExcelPackage())
            {
                var worksheet = package.Workbook.Worksheets.Add("Kodlar");

                // Sarlavhalar
                worksheet.Cells[1, 1].Value = "ID";
                worksheet.Cells[1, 2].Value = "Tuman";
                worksheet.Cells[1, 3].Value = "Kod";
                worksheet.Cells[1, 4].Value = "Yaratilgan";
                worksheet.Cells[1, 5].Value = "Holat";
                worksheet.Cells[1, 6].Value = "Foydalanilgan";

                int row = 2;
                foreach (var c in codes)
                {
                    worksheet.Cells[row, 1].Value = c.Id;
                    worksheet.Cells[row, 2].Value = c.District;
                    worksheet.Cells[row, 3].Value = c.GeneratedCode;
                    worksheet.Cells[row, 4].Value = c.CreatedAt.ToString("yyyy-MM-dd HH:mm");
                    worksheet.Cells[row, 5].Value = c.Used ? "✅" : "❌";
                    worksheet.Cells[row, 6].Value = c.UsedAt == null ? "🕵🏼" : c.UsedAt?.ToString("yyyy-MM-dd HH:mm");
                    row++;
                }

                worksheet.Cells.AutoFitColumns();

                // Faylni tanlash oynasi
                using (var saveDialog = new SaveFileDialog())
                {
                    saveDialog.Filter = "Excel fayllar (*.xlsx)|*.xlsx";
                    saveDialog.FileName = $"Kodlar_{DateTime.Now:yyyyMMdd_HHmm}.xlsx";

                    if (saveDialog.ShowDialog() == DialogResult.OK)
                    {
                        var fileInfo = new FileInfo(saveDialog.FileName);
                        package.SaveAs(fileInfo);
                        MessageBox.Show("Excel fayl muvaffaqiyatli saqlandi!", "✅ OK", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    }
                }
            }
        }

        private void dataShows_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            //LoadCodeList();
        }

        private void AllGenerateKeyPage_Load_1(object sender, EventArgs e)
        {
            LoadCodeList();
        }
    }
}

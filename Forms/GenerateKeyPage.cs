using murojat_application.Services;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace murojat_application.Forms
{
    public partial class GenerateKeyPage : Form
    {
        private readonly SuperAdminService _superAdminService;
        private readonly AdminsService _adminsService;
        private readonly ApplicationsService _applicationsService;
        private readonly ApplicationResponseService _applicationResponseService;

        public GenerateKeyPage(
            SuperAdminService superAdminService,
            AdminsService adminsService,
            ApplicationsService applicationsService,
            ApplicationResponseService applicationResponseService
        )
        {
            _superAdminService = superAdminService;
            _adminsService = adminsService;
            _applicationsService = applicationsService;
            _applicationResponseService = applicationResponseService;
            InitializeComponent();
        }

        private void GenerateKeyPage_Load(object sender, EventArgs e)
        {
            var districts = new[]
            {
            "Navoiy shaxri","Konimex tumani", "Karmana tumani", "Qiziltepa tumani",
            "Xatirchi tumani", "Navbahor tumani", "Nurota tumani",
            "Tomdi tumani", "Uchquduq tumani","Zarafshon shaxri","Garg'on shaxri"
            };

            regionShow.Items.AddRange(districts);
        }

        private void regionShow_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void GeneratorKey_Click(object sender, EventArgs e)
        {
            var selectedDistrict = regionShow.SelectedItem?.ToString();

            if (string.IsNullOrWhiteSpace(selectedDistrict))
            {
                MessageBox.Show("Iltimos, tuman tanlang!", "Xatolik", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            var newCode = _superAdminService.GenerateCode(selectedDistrict);
            KeyTextCode.Text = newCode.GeneratedCode;

            MessageBox.Show($"Kod generatsiya qilindi:\n{newCode.GeneratedCode}", "Muvaffaqiyatli", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void KeyTextCode_TextChanged(object sender, EventArgs e)
        {

        }

        private void button2_Click(object sender, EventArgs e)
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

        private void button1_Click(object sender, EventArgs e)
        {
            Hide();
            var allGenerateKeyForm = new AllGenerateKeyPage(
                _superAdminService,
                _adminsService,
                _applicationsService,
                _applicationResponseService
            );
            allGenerateKeyForm.ShowDialog();
        }
    }
}

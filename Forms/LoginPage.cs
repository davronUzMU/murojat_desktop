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
    public partial class LoginPage : Form
    {

        private readonly ApplicationsService _applicationsService;

        private readonly AdminsService _adminsService;

        private readonly ApplicationResponseService _applicationResponseService;

        private readonly SuperAdminService _superAdminService;

        public LoginPage(
            ApplicationsService applicationsService,
            AdminsService adminsService,
            ApplicationResponseService applicationResponseService,
            SuperAdminService superAdminService


        )
        {
            _applicationsService = applicationsService;
            _adminsService = adminsService;
            _applicationResponseService = applicationResponseService;
            _superAdminService = superAdminService;

            InitializeComponent();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            Hide();
            var form1 = new Form1(_applicationsService, _superAdminService, _applicationResponseService, _adminsService);
            form1.ShowDialog();
        }
        //}

        private void login_button_Click(object sender, EventArgs e)
        {
            string inputName = usenameOrFullnameTextBox.Text.Trim();
            string inputCode = passwortTextBox.Text.Trim();

            // 1. SuperAdmin login
            if (_superAdminService.Login(inputName, inputCode))
            {
                MessageBox.Show("SuperAdmin sifatida tizimga kirdingiz!", "Tizim", MessageBoxButtons.OK, MessageBoxIcon.Information);
                Hide();
                var superAdminForm = new SuperAdminPage(
                    _superAdminService,
                    _adminsService,
                    _applicationsService,
                    _applicationResponseService
                );
                superAdminForm.ShowDialog();
                Close();
                return;
            }

            // 2. Oddiy admin login
            var admin = _adminsService.LoginWithCode(inputName, inputCode);
            if (admin != null)
            {
                MessageBox.Show($"Admin sifatida tizimga kirdingiz! Hudud: {admin.District}", "Tizim", MessageBoxButtons.OK, MessageBoxIcon.Information);
                Hide();
                var adminForm = new AdminPage(
                   
                    _applicationsService,
                    _applicationResponseService,
                    _adminsService,
                    _superAdminService,
                    
                     admin
                );
                adminForm.ShowDialog();
                Close();
                return;
            }

            // 3. Noto‘g‘ri login
            MessageBox.Show("Login ma’lumotlari noto‘g‘ri!", "Xatolik", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }


        private void usenameOrFullnameTextBox_TextChanged(object sender, EventArgs e)
        {

        }

        private void passwortTextBox_TextChanged(object sender, EventArgs e)
        {

        }
    }
}

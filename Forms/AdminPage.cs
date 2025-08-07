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
    public partial class AdminPage : Form
    {
        private readonly ApplicationsService _applicationsService;
        private readonly ApplicationResponseService _applicationResponseService;
        private readonly AdminsService _adminsService;
        private readonly SuperAdminService _superAdminService;
        private readonly Models.Admin _admin;


        public AdminPage(
            ApplicationsService applicationsService,
            ApplicationResponseService applicationResponseService,
            AdminsService adminsService,
            SuperAdminService superAdminService,
            Models.Admin admin
        )
        {
            _applicationsService = applicationsService;
            _applicationResponseService = applicationResponseService;
            _adminsService = adminsService;
            _superAdminService = superAdminService;
            _admin = admin;
            InitializeComponent();
            dataGridView1.CellClick += dataGridView1_CellClick;
        }
        private void AdminPage_Load(object sender, EventArgs e)
        {
            LoadApplications();
        }

        private void LogOut_Click(object sender, EventArgs e)
        {
            Hide();
            var loginForm = new LoginPage(
                _applicationsService,
                _adminsService,
                _applicationResponseService,
                _superAdminService
            );

            loginForm.ShowDialog();

        }

        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }


        private void LoadApplications()
        {
            var apps = _applicationsService.GetByDistrict(_admin.District);
            var responses = _applicationResponseService.GetAll();

            dataGridView1.Rows.Clear();
            dataGridView1.Columns.Clear();

            dataGridView1.Columns.Add("Id", "ID");
            dataGridView1.Columns.Add("FullName", "F.I.O");
            dataGridView1.Columns.Add("Phone", "Telefon");
            dataGridView1.Columns.Add("Message", "Xabar");
            dataGridView1.Columns.Add("CreatedAt", "Yaratilgan");
            dataGridView1.Columns.Add("IsResponded", "Javob holati");

            var respondBtn = new DataGridViewButtonColumn
            {
                HeaderText = "Javob",
                Text = "Javob berish",
                UseColumnTextForButtonValue = true,
                Name = "Respond"
            };

            dataGridView1.Columns.Add(respondBtn);

            foreach (var app in apps)
            {
                bool isResponded = responses.Any(r => r.ApplicationId == app.Id);

                dataGridView1.Rows.Add(
                    app.Id,
                    app.FullName,
                    app.Phone,
                    app.MessageText,
                    app.CreatedAt.ToString("yyyy-MM-dd HH:mm"),
                    isResponded ? "✅" : "❌"
                );
            }
        }

        private void dataGridView1_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0 || e.ColumnIndex < 0)
                return;

            var id = Convert.ToInt32(dataGridView1.Rows[e.RowIndex].Cells["Id"].Value);

            if (dataGridView1.Columns[e.ColumnIndex].Name == "Respond")
            {
                var responseForm = new ApplicationResposePage(_applicationsService,
                    _applicationResponseService, 
                    _adminsService, 
                    _superAdminService
                    , id, 
                    _admin);
                responseForm.ShowDialog();

                // Forma yopilgach yangilaymiz
                LoadApplications();
            }
        }
    }
}

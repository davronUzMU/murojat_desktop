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
using static System.Runtime.InteropServices.Marshalling.IIUnknownCacheStrategy;

namespace murojat_application.Forms
{
    public partial class ApplicationResposePage : Form
    {
        private readonly ApplicationsService _applicationsService;
        private readonly ApplicationResponseService _applicationResponseService;
        private readonly AdminsService _adminsService;
        private readonly SuperAdminService _superAdminService;
        private readonly int _applicationId;
        private readonly Models.Admin _admin;

        public ApplicationResposePage(
            ApplicationsService applicationsService,
            ApplicationResponseService applicationResponseService,
            AdminsService adminsService,
            SuperAdminService superAdminService,
            int applicationId,
            Models.Admin admin
        )
        {
            _applicationsService = applicationsService;
            _applicationResponseService = applicationResponseService;
            _adminsService = adminsService;
            _superAdminService = superAdminService;
            _applicationId = applicationId;
            _admin = admin;
            InitializeComponent();
        }

        private void ApplicationResposePage_Load(object sender, EventArgs e)
        {
            var application = _applicationsService.GetById(_applicationId);
            if (application != null)
            {
                label1.Text = $"F.I.O: {application.FullName}\n" +
                                 $"Telefon: {application.Phone}\n" +
                                 $"Xabar: {application.MessageText}\n" +
                                 $"Sanasi: {application.CreatedAt:yyyy-MM-dd HH:mm}";
            }
        }

        private void AppResposeData_TextChanged(object sender, EventArgs e)
        {

        }

        private void add_Click(object sender, EventArgs e)
        {
            string responseText = AppResposeData.Text.Trim();

            if (string.IsNullOrWhiteSpace(responseText))
            {
                MessageBox.Show("Javob matni bo‘sh bo‘lishi mumkin emas!", "Xatolik", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            _applicationResponseService.AddResponse(_applicationId, _admin.Id, responseText);
            MessageBox.Show("Javob muvaffaqiyatli saqlandi!", "Tizim", MessageBoxButtons.OK, MessageBoxIcon.Information);
            Close();
        }

        private void buttonOut_Click(object sender, EventArgs e)
        {
            Close();
        }
    }
}

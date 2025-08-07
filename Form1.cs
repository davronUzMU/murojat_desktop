using murojat_application.Services;

namespace murojat_application
{
    public partial class Form1 : Form
    {
        private readonly ApplicationsService _applicationsService;

        private readonly AdminsService _adminsService;

        private readonly ApplicationResponseService _applicationResponseService;

        private readonly SuperAdminService _superAdminService;


        public Form1(
            ApplicationsService applicationsService,
            SuperAdminService superAdminService,
            ApplicationResponseService applicationResponseService,
            AdminsService adminsService
        )
        {
            _applicationsService = applicationsService;
            _superAdminService = superAdminService;
            _applicationResponseService = applicationResponseService;
            _adminsService = adminsService;
            InitializeComponent();
        }


        private void Form1_Load(object sender, EventArgs e)
        {

        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void button1_Click(object sender, EventArgs e)
        {
            Hide();
            var loginPage = new Forms.LoginPage(_applicationsService,_adminsService,_applicationResponseService,_superAdminService);
            loginPage.ShowDialog();
        }
    }
}

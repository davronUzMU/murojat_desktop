using Microsoft.EntityFrameworkCore;
using murojat_application.Data;
using murojat_application.Repositories;
using murojat_application.Services;

namespace murojat_application
{
    internal static class Program
    {
        /// <summary>
        ///  The main entry point for the application.
        /// </summary>
        [STAThread]
        static void Main()
        {
            // To customize application configuration such as set high DPI settings or default font,
            // see https://aka.ms/applicationconfiguration.
            ApplicationConfiguration.Initialize();

            var optionsBuilder = new DbContextOptionsBuilder<AppDbContext>();
            optionsBuilder.UseNpgsql("Host=192.168.1.99;Database=murojat_data;Username=postgres;Password=123456a");

            var context = new AppDbContext(optionsBuilder.Options);

            IApplicationRepository applicationRepository = new ApplicationResponse(context);
            ApplicationsService applicationService = new ApplicationsService(applicationRepository);


            IAdminCodeLogRepository adminCodeLogRepository = new AdminCodeLogRepository(context);
            SuperAdminService superAdminService = new SuperAdminService(adminCodeLogRepository);

            IApplicationResponseRepository applicationResponseRepository = new ApplicationResponseRepository(context);
            ApplicationResponseService applicationResponseService = new ApplicationResponseService(applicationResponseRepository);

            IAdminRepository adminRepository = new AdminRepository(context);
            AdminsService adminService = new AdminsService(adminRepository,adminCodeLogRepository);



            Application.Run(new Form1(applicationService,superAdminService,applicationResponseService,adminService));
        }
    }
}
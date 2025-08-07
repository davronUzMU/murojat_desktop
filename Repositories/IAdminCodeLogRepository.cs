using murojat_application.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace murojat_application.Repositories
{
    public interface IAdminCodeLogRepository
    {
        List<AdminCodeLog> GetAAll();
        AdminCodeLog AddAdminCodeLog(AdminCodeLog admin);
        AdminCodeLog EditAdminCodeLog(AdminCodeLog admin);
        void DeleteAdminCodeLog(int id);
    }
}

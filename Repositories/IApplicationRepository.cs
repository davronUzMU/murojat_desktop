using murojat_application.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace murojat_application.Repositories
{
    public interface IApplicationRepository
    {
        List<Applications> GetAppAll();
        Applications GetAppById(int id);

        void DeleteA(int id);
    }
}

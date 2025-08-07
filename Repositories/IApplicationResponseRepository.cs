using murojat_application.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace murojat_application.Repositories
{
    public interface IApplicationResponseRepository
    {
        List<Models.ApplicationResponse> GetAAll();
        Models.ApplicationResponse GetAById(int id);
        Models.ApplicationResponse AddA(Models.ApplicationResponse admin);
        Models.ApplicationResponse EditA(Models.ApplicationResponse admin);
        void DeleteA(int id);
    }
}

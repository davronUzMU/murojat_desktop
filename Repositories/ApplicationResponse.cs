using murojat_application.Data;
using murojat_application.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace murojat_application.Repositories
{
    public class ApplicationResponse : IApplicationRepository
    {
        private readonly AppDbContext _context;

        public ApplicationResponse(AppDbContext context)
        {
            _context = context;
        }

        public void DeleteA(int id)
        {
            var application = _context.Applications.Find(id);
            if (application != null) {
                _context.Applications.Remove(application);
                _context.SaveChanges();
            }
        }

        public List<Applications> GetAppAll()
        {
            return _context.Applications.ToList();

        }

        public Applications GetAppById(int id)
        {
            return _context.Applications.Find(id);
          
        }
    }
}

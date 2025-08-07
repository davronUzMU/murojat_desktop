using murojat_application.Data;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace murojat_application.Repositories
{
    public class ApplicationResponseRepository : IApplicationResponseRepository
    {
        private readonly AppDbContext _context;
        public ApplicationResponseRepository(AppDbContext context)
        {
            _context = context;
        }
        public Models.ApplicationResponse AddA(Models.ApplicationResponse admin)
        {
            _context.ApplicationResponses.Add(admin);
            _context.SaveChanges();
            return admin;
        }

        public void DeleteA(int id)
        {
            var applicationResponse = _context.ApplicationResponses.Find(id);
            if (applicationResponse != null)
            {
                _context.ApplicationResponses.Remove(applicationResponse);
                _context.SaveChanges();
            }
            else
            {
                throw new KeyNotFoundException("ApplicationResponse not found with the given id.");
            }
        }

        public Models.ApplicationResponse EditA(Models.ApplicationResponse admin)
        {
            _context.ApplicationResponses.Update(admin);
            _context.SaveChanges();
            return admin;
        }

        public List<Models.ApplicationResponse> GetAAll()
        {
            return _context.ApplicationResponses.ToList();
        }

        public Models.ApplicationResponse GetAById(int id)
        {
            var applicationResponse = _context.ApplicationResponses.Find(id);
            if (applicationResponse != null)
            {
                return applicationResponse;
            }
            else
            {
                throw new KeyNotFoundException("ApplicationResponse not found with the given id.");
            }
        }
    }
}

using murojat_application.Data;
using murojat_application.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace murojat_application.Repositories
{
    public class AdminCodeLogRepository : IAdminCodeLogRepository
    {
        private readonly AppDbContext _context;

        public AdminCodeLogRepository(AppDbContext context)
        {
            _context = context;
        }
        public AdminCodeLog AddAdminCodeLog(AdminCodeLog admin)
        {
            _context.AdminCodes.Add(admin);
            _context.SaveChanges();
            return admin;
        }

        public void DeleteAdminCodeLog(int id)
        {
            var adminCodeLog = _context.AdminCodes.Find(id);
            if (adminCodeLog != null)
            {
                _context.AdminCodes.Remove(adminCodeLog);
                _context.SaveChanges();
            }
            else
            {
                throw new KeyNotFoundException("AdminCodeLog not found with the given id.");
            }
        }

        public AdminCodeLog EditAdminCodeLog(AdminCodeLog admin)
        {
            _context.AdminCodes.Update(admin);
            _context.SaveChanges();
            return admin;
        }

        public List<AdminCodeLog> GetAAll()
        {
            return _context.AdminCodes.ToList();
        }
    }
}

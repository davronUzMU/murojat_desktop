using murojat_application.Data;
using murojat_application.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace murojat_application.Repositories
{
    public class AdminRepository : IAdminRepository
    {
        private readonly AppDbContext _context;
        public AdminRepository(AppDbContext context)
        {
            _context = context;
        }

        public Admin AddAdmin(Admin admin)
        {
            _context.Admins.Add(admin);
            _context.SaveChanges();
            return admin;
        }

        public void DeleteAdmin(int id)
        {
            var admin = _context.Admins.Find(id);
            if (admin != null)
            {
                _context.Admins.Remove(admin);
                _context.SaveChanges();
            }
            else
            {
                throw new KeyNotFoundException("Admin not found with the given id.");
            }
        }

        public Admin EditAdmin(Admin admin)
        {
            _context.Admins.Update(admin);
            _context.SaveChanges();
            return admin;
        }

        public List<Admin> GetAdminAll()
        {
            return _context.Admins.ToList();
        }

        public Admin GetAdminById(int id)
        {
            var adminss= _context.Admins.Find(id);
            if (adminss == null)
            {
                throw new KeyNotFoundException("Admin not found with the given id.");
            }
            else
            {
                return adminss;
            }
        }
    }
}

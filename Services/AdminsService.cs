using murojat_application.Models;
using murojat_application.Repositories;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace murojat_application.Services
{
    public class AdminsService
    {
        private readonly IAdminRepository _adminRepository;
        private readonly IAdminCodeLogRepository _codeLogRepository;

        public AdminsService(IAdminRepository adminRepository, IAdminCodeLogRepository codeLogRepository)
        {
            _adminRepository = adminRepository;
            _codeLogRepository = codeLogRepository;
        }

        public Admin? LoginWithCode(string fullname, string code)
        {
            // Avval mavjud adminni tekshiramiz
            var existingAdmin = _adminRepository
                .GetAdminAll()
                .FirstOrDefault(x => x.FullName == fullname && x.Code == code);

            if (existingAdmin != null)
            {
                return existingAdmin;
            }

            // Agar mavjud bo'lmasa, codeLog ni tekshiramiz
            var codeLog = _codeLogRepository
                .GetAAll()
                .FirstOrDefault(x => x.GeneratedCode == code && !x.Used);

            if (codeLog == null)
                return null;

            // Yangi admin yaratamiz
            var newAdmin = new Admin
            {
                FullName = fullname,
                Code = code,
                District = codeLog.District,
                IsActive = true,
                CreatedAt = DateTime.UtcNow
            };

            // Admin qo‘shamiz
            _adminRepository.AddAdmin(newAdmin);

            // Kodni ishlatilgan deb belgilaymiz
            codeLog.Used = true;
            codeLog.UsedAt = DateTime.UtcNow;
            _codeLogRepository.EditAdminCodeLog(codeLog);

            return newAdmin;
        }


        public List<Admin> GetAllAdmins() => _adminRepository.GetAdminAll();

        public void DeleteAdmin(int id) => _adminRepository.DeleteAdmin(id);

       
    }
}

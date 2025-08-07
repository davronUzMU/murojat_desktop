using DotNetEnv;
using murojat_application.Models;
using murojat_application.Repositories;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace murojat_application.Services
{
    public class SuperAdminService
    {
        private readonly IAdminCodeLogRepository _codeLogRepository;


        public SuperAdminService(IAdminCodeLogRepository codeLogRepository)
        {
            _codeLogRepository = codeLogRepository;
        }

        public bool Login(string username, string code)
        {
            var expectedUsername = "superAdmin";
            var expectedCode = "✅Mj877W#f3O^e&rR🗳️SkrrM0*~3";

            return username == expectedUsername
                && code == expectedCode;
        }

        public AdminCodeLog GenerateCode(string district)
        {
            var generatedCode = Guid.NewGuid().ToString("N")[..16].ToUpper(); // 16 ta belgili random kod

            var codeLog = new AdminCodeLog
            {
                GeneratedCode = generatedCode,
                District = district,
                CreatedAt = DateTime.UtcNow
            };

            _codeLogRepository.AddAdminCodeLog(codeLog);
            return codeLog;
        }

        public List<AdminCodeLog> GetAllGeneratedCodes() => _codeLogRepository.GetAAll();

    }
}

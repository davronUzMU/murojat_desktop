using murojat_application.Models;
using murojat_application.Repositories;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace murojat_application.Services
{
    public class ApplicationsService
    {
        private readonly IApplicationRepository _applicationRepository;

        public ApplicationsService(IApplicationRepository applicationRepository)
        {
            _applicationRepository = applicationRepository;
        }

        public List<Applications> GetAll() => _applicationRepository.GetAppAll();

        public Applications? GetById(int id) => _applicationRepository.GetAppById(id);

        public List<Applications> GetByDistrict(string district)
        {
            return _applicationRepository
                .GetAppAll()
                .Where(a => a.District == district)
                .ToList();
        }
        public void Delete(int id)
        {
            _applicationRepository.DeleteA(id);
        }
    }
}

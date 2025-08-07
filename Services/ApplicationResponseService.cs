using murojat_application.Repositories;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace murojat_application.Services
{
    public class ApplicationResponseService
    {
        private readonly IApplicationResponseRepository _responseRepository;

        public ApplicationResponseService(IApplicationResponseRepository responseRepository)
        {
            _responseRepository = responseRepository;
        }

        public Models.ApplicationResponse AddResponse(int appId, long adminId, string text)
        {
            var response = new Models.ApplicationResponse
            {
                ApplicationId = appId,
                AdminId = adminId,
                ResponseText = text,
                CreatedAt = DateTime.UtcNow
            };

            return _responseRepository.AddA(response);
        }

        public Models.ApplicationResponse EditApplicationResponse(Models.ApplicationResponse response)
        {
            if (response == null)
                throw new ArgumentNullException(nameof(response));

            if (response.Id <= 0)
            {
                throw new ArgumentException("Invalid response ID.", nameof(response.Id));
            }
            if (string.IsNullOrWhiteSpace(response.ResponseText))
            {
                throw new ArgumentException("Response text cannot be empty.", nameof(response.ResponseText));
            }
            var res= _responseRepository.GetAById(response.Id);
            res.ApplicationId = response.Id;
            res.AdminId = response.AdminId;
            res.ResponseText = response.ResponseText;
            res.CreatedAt = DateTime.UtcNow;

            return _responseRepository.EditA(res);
        }
        public List<Models.ApplicationResponse> GetAll() => _responseRepository.GetAAll();

        public Models.ApplicationResponse? GetById(int id) => _responseRepository.GetAById(id);

        public void Delete(int id) => _responseRepository.DeleteA(id);

    }
}

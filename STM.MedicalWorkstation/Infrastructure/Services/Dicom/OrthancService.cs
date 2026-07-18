using STM.MedicalWorkstation.Application.Interfaces;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Linq;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Text;
using System.Threading.Tasks;

namespace STM.MedicalWorkstation.Infrastructure.Services.Dicom
{
    public class OrthancService : IOrthancService
    {
        public HttpClient Client { get; }

        public OrthancService()
        {
#if DEBUG
            string baseUrl = "http://localhost:8042/";
            string username = "alice";
            string password = "alicePassword";

#else
            string baseUrl = ConfigurationManager.AppSettings["Orthanc:BaseUrl"];
            string username = ConfigurationManager.AppSettings["Orthanc:User"];
            string password = ConfigurationManager.AppSettings["Orthanc:Password"];
            
#endif
            if (!Uri.TryCreate(baseUrl, UriKind.Absolute, out var baseUri))
                throw new InvalidOperationException("Orthanc base URL is not configured or invalid.");

            Client = new HttpClient { BaseAddress = baseUri };

            // encode username:password thành Base64
            var byteArray = Encoding.ASCII.GetBytes($"{username}:{password}");
            Client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue(
                "Basic", Convert.ToBase64String(byteArray)
                );
        }
    }

}

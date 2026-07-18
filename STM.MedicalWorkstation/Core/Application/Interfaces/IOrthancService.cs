using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Http;
using System.Text;
using System.Threading.Tasks;

namespace STM.MedicalWorkstation.Application.Interfaces
{
    public interface IOrthancService
    {
        HttpClient Client { get; }
    }

}

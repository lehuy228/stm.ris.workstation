using STM.MedicalWorkstation.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace STM.MedicalWorkstation.Application.Interfaces
{
    public interface ISeriesService
    {
        Task<List<Series>> GetSeriesByStudyIdAsync(string studyId);
        Task<List<Series>> FindKeyObjectSeriesAsync(string studyId);
        Task<string> DownloadSeriesAsync(string instanceId, string saveFolder);
    }

}

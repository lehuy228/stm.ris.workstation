using STM.MedicalWorkstation.Application.Interfaces;
using STM.MedicalWorkstation.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.IO;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Net.Http.Json;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;

namespace STM.MedicalWorkstation.Infrastructure.Services.Dicom
{
    public class SeriesService : ISeriesService
    {
        private readonly HttpClient _client;

        public SeriesService(IOrthancService orthancService)
        {
            _client = orthancService.Client;
        }

        public async Task<List<Series>> FindKeyObjectSeriesAsync(string studyId)
        {
            var result = new List<Series>();

            var studyResponse = await _client.GetAsync($"/studies/{studyId}");
            studyResponse.EnsureSuccessStatusCode();

            var studyJson = await studyResponse.Content.ReadAsStringAsync();
            var studyObj = JsonDocument.Parse(studyJson).RootElement;

            if (!studyObj.TryGetProperty("Series", out var seriesArray))
                return result;

            foreach (var seriesIdElem in seriesArray.EnumerateArray())
            {
                string seriesId = seriesIdElem.GetString();

                var seriesResponse = await _client.GetAsync($"/series/{seriesId}");
                seriesResponse.EnsureSuccessStatusCode();

                var seriesJson = await seriesResponse.Content.ReadAsStringAsync();
                var seriesObj = JsonDocument.Parse(seriesJson).RootElement;

                string modality = GetString(seriesObj.GetProperty("MainDicomTags"), "Modality");
                string description = GetString(seriesObj.GetProperty("MainDicomTags"), "SeriesDescription");

                // 3. Lọc series KO
                if (string.Equals(modality, "KO", StringComparison.OrdinalIgnoreCase) ||
                    string.Equals(description, "Series of Key Object instances", StringComparison.OrdinalIgnoreCase))
                {
                    var seriesInfo = new Series
                    {
                        ID = seriesId,
                        Modality = modality,
                        SeriesDescription = description,
                        Instances = new List<string>()
                    };
                    //if (seriesObj.TryGetProperty("Instances", out var instanceArray))
                    //{
                    //    foreach (var instanceElem in instanceArray.EnumerateArray())
                    //    {
                    //        seriesInfo.Instances.Add(instanceElem.GetString());
                    //    }
                    //}
                    seriesInfo.Instances.Add(seriesIdElem.GetString());
                    result.Add(seriesInfo);
                }
            }

            return result;
        }

        private string GetString(JsonElement element, string propertyName)
        {
            return element.TryGetProperty(propertyName, out var prop) ? prop.GetString() : null;
        }

        public async Task<List<Series>> GetSeriesByStudyIdAsync(string studyId)
        {
            var response = await _client.GetFromJsonAsync<List<JsonElement>>($"/studies/{studyId}/series");
            var result = new List<Series>();

            foreach (var item in response)
            {
                var series = new Series();

                // ID
                if (item.TryGetProperty("ID", out var idProp))
                {
                    series.ID = idProp.GetString();
                }

                // MainDicomTags
                if (item.TryGetProperty("MainDicomTags", out var dicomTags))
                {
                    series.SeriesNumber = TryGetString(dicomTags, "SeriesNumber");
                    series.SeriesDescription = TryGetString(dicomTags, "SeriesDescription");
                    series.Modality = TryGetString(dicomTags, "Modality");
                    series.SeriesInstance = TryGetString(dicomTags, "SeriesInstanceUID");

                    // Parse SeriesDate
                    var seriesDateStr = TryGetString(dicomTags, "SeriesDate");
                    if (DateTime.TryParseExact(seriesDateStr, "yyyyMMdd", null, System.Globalization.DateTimeStyles.None, out var seriesDate))
                    {
                        series.SeriesDate = seriesDate;
                    }

                    // Parse SeriesTime
                    var seriesTimeStr = TryGetString(dicomTags, "SeriesTime");
                    if (DateTime.TryParseExact(seriesTimeStr, "HHmmss.ffffff", null, System.Globalization.DateTimeStyles.None, out var seriesTime))
                    {
                        series.SeriesTime = seriesTime;
                    }
                }

                result.Add(series);
            }

            return result;
        }
        private string TryGetString(JsonElement element, string propertyName)
        {
            return element.TryGetProperty(propertyName, out var prop) && prop.ValueKind == JsonValueKind.String
                ? prop.GetString()
                : null;
        }

        public async Task<string> DownloadSeriesAsync(string instanceId, string saveFolder)
        {

            if (!Directory.Exists(saveFolder))
                Directory.CreateDirectory(saveFolder);

            var resp = await _client.GetAsync($"/instances/{instanceId}/file");
            resp.EnsureSuccessStatusCode();

            var dicomData = await resp.Content.ReadAsByteArrayAsync();
            string filePath = Path.Combine(saveFolder, instanceId + ".dcm");

            File.WriteAllBytes(filePath, dicomData);


            return filePath;
        }
    }

}

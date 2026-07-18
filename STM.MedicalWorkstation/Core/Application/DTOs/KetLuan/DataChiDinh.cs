using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace STM.MedicalWorkstation.Application.DTOs
{
    public class ChiDinhResponse
    {
        public DataChiDinh Data { get; set; }

        public string Message { get; set; }

        public bool Success { get; set; }

        public int StatusCode { get; set; }
    }

    public class DataChiDinh
    {
        public string Id { get; set; }

        public string SoVaoVien { get; set; }

        public BenhNhan BenhNhan { get; set; }

        public ChiDinh ChiDinh { get; set; }

        public DateTime CreatedAt { get; set; }

        public List<object> Files { get; set; }
        public int Version { get; set; }
    }
}

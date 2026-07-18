using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace STM.MedicalWorkstation.Application.DTOs.KetLuan
{
    public class DanhMucDichVuResponse
    {
        public string version { get; set; }
        public string madichvu { get; set; }
        public string tendichvu { get; set; }
        public string modality { get; set; }
        public bool chibn100 { get; set; }
        public decimal gia_yeucau { get; set; }
        public DateTime createdAt { get; set; }
        public string id { get; set; }
    }
}

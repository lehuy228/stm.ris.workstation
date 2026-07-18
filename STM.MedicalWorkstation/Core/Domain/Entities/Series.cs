using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace STM.MedicalWorkstation.Domain.Entities
{
    public class Series
    {
        public string ID { get; set; }
        public string SeriesNumber { get; set; }
        public string SeriesDescription { get; set; }
        public string Modality { get; set; }
        public DateTime SeriesDate { get; set; }
        public DateTime SeriesTime { get; set; }
        public string SeriesInstance { get; set; }
        public List<string> Instances { get; set; }
       
    }
}

using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace STM.MedicalWorkstation.Domain.Entities
{
    public class PrinterDicom
    {
        public string Description { get; set; }
        public string Hostname { get; set; }
        public string AETitle { get; set; }
        public int Port { get; set; }
        
    }

    public class PrinterDicomData
    {
        public string CallingAETitle { get; set; }
        public List<PrinterDicom> Printers { get; set; } = new List<PrinterDicom>();
    }
}

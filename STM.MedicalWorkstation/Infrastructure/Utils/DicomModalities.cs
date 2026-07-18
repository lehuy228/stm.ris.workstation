using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace STM.MedicalWorkstation.Infrastructure.Utils
{
    public static class DicomModalities
    {
        public static readonly List<string> All = new List<string>
        {
            "CR",
            "CT",
            "DOC",
            "DR",
            "DX",
            "MG",
            "MR",
            "NM",
            "OT",
            "PT",
            "PX",
            "RTDOSE",
            "RTSTRUCT",
            "RTPLAN",
            "SEG",
            "SR",
            "XA",
            "US",
            "XC"
        };
    }
}

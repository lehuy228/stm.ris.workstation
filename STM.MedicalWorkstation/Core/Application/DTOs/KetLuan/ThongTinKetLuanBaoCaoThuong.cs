using DevExpress.XtraReports.UI;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace STM.MedicalWorkstation.Application.DTOs.KetLuan
{
    public class ThongTinKetLuanBaoCaoThuong
    {
        public ChiDinhDichVuResponse ChiDinhDichVu { get; set; }
        public string TGBacSiChiDinh {get;set;}
        public string TGBacSiKetLuan { get; set; }
        public string MoTa { get; set; }
        public string KetLuan { get; set; }
        public string KhuyenNghi { get; set; }
        public string GioiTinhConvert { get; set; }
        public string TenBacSiKetLuan { get; set; }
        public string AnhChuKy { get; set; }
        public ImageItem Image1 { get; set; } = null;
        public ImageItem Image2 { get; set; } = null;
        public ImageItem Image3 { get; set; } = null;
        public ImageItem Image4 { get; set; } = null;
    }

    public class ImageItem
    {
        public string Path { get; set; }
    }
}

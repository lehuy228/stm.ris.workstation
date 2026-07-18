using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace STM.MedicalWorkstation.Application.DTOs.KetLuan
{
    public class ChiDinhDichVuDataGridView
    {
        public string MaBenhNhan { get; set; }
        public DateTime NgaySinh { get; set; }
        public int GioiTinh { get; set; }
        public string HoTen { get; set; }
        public DateTime TuNgayBHYT { get; set; }
        public DateTime DenNgayBHYT { get; set; }
        public string MaBHYT { get; set; }
        public string XaPhuong { get; set; }
        public string TinhThanh { get; set; }
        public string DanToc { get; set; }

        public string Sovaovien { get; set; }
        public string MaChiDinh { get; set; }
        public string SoPhieuChiDinh { get; set; }
        public string MaDichVu { get; set; }
        public string TenDichVu { get; set; }
        public string SoLuong { get; set; }
        public string Modality { get; set; }
        public string MaBacSiChiDinh { get; set; }
        public string TenBacSiChiDinh { get; set; }
        public DateTime Thoigianthuchien { get; set; }
        public string MaNoiChiDinh { get; set; }
        public string TenNoiChiDinh { get; set; }
        public string TrangThai { get; set; }
        public string UpdatedAt {   get; set; }
        public string  Id {  get; set; }
    }
}

using DevExpress.XtraEditors;
using DevExpress.XtraEditors.Controls;
using STM.MedicalWorkstation.Application.DTOs.KetLuan;
using STM.MedicalWorkstation.Infrastructure.Utils;
using System;
using System.Linq;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace STM.MedicalWorkstation.Presentation.Configuration
{
    public partial class SuggestionForm : XtraForm
    {
        private string _id { get; set; }
        private DanhMucDichVuGridView _dichVu { get; set; }

        public SuggestionForm(string id = null, DanhMucDichVuGridView dichVu = null)
        {
            InitializeComponent();
            _id = id;
            _dichVu = dichVu;
        }

        private  void SuggestionForm_Load(object sender, EventArgs e)
        {
             LoadData();
        }

        private async Task LoadData()
        {
            try
            {
                _txTenDichVu.Text = _dichVu.tendichvu;

                if (_id != null)
                {
                    var goiY = await ServiceLocator.RisService.GetGoiYKetLuanById(_id);
                    if (goiY != null)
                    {
                        
                        _txName.Text = goiY.name;
                        _richKetLuan.Text = goiY.kqcls_ketluan;
                        _richKhuyenNghi.Text = goiY.kqcls_denghi;
                        _richMoTa.Text = goiY.kqcls_mota;
                    }
                }
            }
            catch (Exception ex)
            {
                XtraMessageBox.Show($"Lỗi khi tải dữ liệu gợi ý: {ex.Message}");
            }
        }

        private async void _btnSave_Click(object sender, EventArgs e)
        {
            try
            {
                if (string.IsNullOrEmpty(_txName.Text))
                {
                    MessageBox.Show("Bạn chưa nhập tên!", "Cảnh báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    _txName.Focus(); 
                    return;
                }
                var request = new GoiYKetLuanRequest
                {
                    name = _txName.Text,
                    madichvu = _dichVu.madichvu,
                    kqcls_ketluan = _richKetLuan.Text,
                    kqcls_denghi = _richKhuyenNghi.Text,
                    kqcls_mota = _richMoTa.Text
                };

                GoiYKetLuanResponse result;

                if (string.IsNullOrEmpty(_id))
                {
                    result = await ServiceLocator.RisService.TaoMoiGoiYKetLuanAsync(request);
                    XtraMessageBox.Show("Tạo mới gợi ý kết luận thành công!", "Thông báo",
                        MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                else
                {
                    result = await ServiceLocator.RisService.CapNhatGoiYKetLuanAsync(request, _id);
                    XtraMessageBox.Show("Cập nhật gợi ý kết luận thành công!", "Thông báo",
                        MessageBoxButtons.OK, MessageBoxIcon.Information);
                }

                this.DialogResult = DialogResult.OK;
                this.Close();
            }
            catch (Exception ex)
            {
                XtraMessageBox.Show($"Lỗi khi lưu gợi ý kết luận: {ex.Message}", "Lỗi",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void _btnClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}


public class DichVuDisplay
{
    public string Ma { get; set; }
    public string Ten { get; set; }

    public override string ToString()
    {
        return Ten; // hiển thị tên
    }
}
using STM.MedicalWorkstation.Application.DTOs.KetLuan;
using STM.MedicalWorkstation.Infrastructure.Utils;
using DevExpress.XtraEditors;
using System;
using System.Drawing;
using System.IO;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace STM.MedicalWorkstation.Presentation.Configuration
{
    public partial class SignatureForm : XtraForm
    {
        private readonly Guid? _id;

        public SignatureForm()
        {
            InitializeComponent();
        }

        public SignatureForm(Guid id) : this()
        {
            _id = id;
        }

        private async void SignatureForm_Load(object sender, EventArgs e)
        {
            if (_id == null) return;

            try
            {
                var hisUser = await ServiceLocator.SignatureService.GetByIdHisUserKySoAsync(_id.Value);
                if (hisUser == null)
                {
                    XtraMessageBox.Show("Không tìm thấy thông tin người ký số!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                this.Text = hisUser.TenNhanVien;
                _txCCCD.Text = hisUser.CanCuocNhanVien;
                _txMaBS.Text = hisUser.MaNhanVien;
                _txTenBS.Text = hisUser.TenNhanVien;

                // Xử lý Base64 ảnh
                if (!string.IsNullOrEmpty(hisUser.AnhChuKy))
                {
                    try
                    {
                        string base64 = hisUser.AnhChuKy.Trim();
                        if (base64.StartsWith("data:image"))
                        {
                            base64 = base64.Substring(base64.IndexOf(",") + 1);
                        }

                        byte[] imageBytes = Convert.FromBase64String(base64);
                        using (var ms = new MemoryStream(imageBytes))
                        {
                            _picSign.Image = Image.FromStream(ms);
                        }
                    }
                    catch
                    {
                        _picSign.Image = null;
                    }
                }
            }
            catch (Exception ex)
            {
                XtraMessageBox.Show($"Lỗi tải dữ liệu: {ex.Message}", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private async void _btnSave_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(_txMaBS.Text))
            {
                XtraMessageBox.Show("Vui lòng nhập Mã Bác Sĩ!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }


            if (string.IsNullOrWhiteSpace(_txCCCD.Text))
            {
                XtraMessageBox.Show("Vui lòng nhập Căn cước công dân!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            if (string.IsNullOrWhiteSpace(_txTenBS.Text))
            {
                XtraMessageBox.Show("Vui lòng nhập Tên Bác Sĩ!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            try
            {
                var hisUser = new HisUserKySoRequest
                {
                    CanCuocNhanVien = _txCCCD.Text,
                    MaNhanVien = _txMaBS.Text,
                    TenNhanVien = _txTenBS.Text,
                    AnhChuKy = ConvertImageToBase64(_picSign)
                };

                if (_id == null)
                {
                    var created = await ServiceLocator.SignatureService.CreateHisUserKySoAsync(hisUser);
                    if (created != null)
                    {
                        XtraMessageBox.Show("Thêm mới thành công!", "Thành công", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        this.Close();
                    }
                    else
                    {
                        XtraMessageBox.Show("Không thể thêm mới!", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }
                else
                {
                    var updated = await ServiceLocator.SignatureService.UpdateHisUserKySoAsync(_id.Value, hisUser);
                    if (updated != null)
                    {
                        XtraMessageBox.Show("Cập nhật thành công!", "Thành công", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        this.Close();
                    }
                    else
                    {
                        XtraMessageBox.Show("Không thể cập nhật!", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }
            }
            catch (Exception ex)
            {
                XtraMessageBox.Show($"Lỗi khi lưu dữ liệu: {ex.Message}", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void _btnBrowser_Click(object sender, EventArgs e)
        {
            using (var openFileDialog = new OpenFileDialog())
            {
                openFileDialog.Title = "Chọn ảnh chữ ký";
                openFileDialog.Filter = "Ảnh (*.jpg;*.jpeg;*.png;*.bmp)|*.jpg;*.jpeg;*.png;*.bmp";

                if (openFileDialog.ShowDialog() == DialogResult.OK)
                {
                    _picSign.Image = Image.FromFile(openFileDialog.FileName);
                }
            }
        }

        private void _btnAdd_Click(object sender, EventArgs e)
        {
            if (_picSign.Image == null)
            {
                XtraMessageBox.Show("Vui lòng chọn ảnh tích xanh trước khi chèn!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            using (var openFileDialog = new OpenFileDialog())
            {
                openFileDialog.Title = "Chèn thêm ảnh vào chữ ký";
                openFileDialog.Filter = "Ảnh (*.jpg;*.jpeg;*.png;*.bmp)|*.jpg;*.jpeg;*.png;*.bmp";

                if (openFileDialog.ShowDialog() == DialogResult.OK)
                {
                    Image baseImage = (Image)_picSign.Image.Clone();
                    Image overlay = Image.FromFile(openFileDialog.FileName);

                    Bitmap combined = new Bitmap(baseImage.Width, baseImage.Height);
                    using (Graphics g = Graphics.FromImage(combined))
                    {
                        g.DrawImage(baseImage, 0, 0);
                        g.DrawImage(overlay, 20, 20, 24, 24);
                    }

                    _picSign.Image = combined;
                }
            }
        }

        private void _btnClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private string ConvertImageToBase64(PictureBox pictureEdit)
        {
            if (pictureEdit.Image == null)
                return null;

            using (var ms = new MemoryStream())
            {
                pictureEdit.Image.Save(ms, System.Drawing.Imaging.ImageFormat.Png);
                return Convert.ToBase64String(ms.ToArray());
            }
        }
    }
}

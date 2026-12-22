using System;
using System.Windows.Forms;
using QLQuanCaPhe.BLL;
using QLQuanCaPhe.DTO;

namespace QLQuanCaPhe.GUI
{
   
    public partial class FrmNhanVien : Form
    {
        private NhanVienBLL nhanVienBLL = new NhanVienBLL();
        private bool dangTai;

        public FrmNhanVien()
        {
            InitializeComponent();
            GiaoDien.NutXanh(btnThem, btnLamMoi);
            GiaoDien.DinhDangLuoi(dgvNhanVien);
        }

        private void FrmNhanVien_Load(object sender, EventArgs e)
        {
            cboLocChucVu.SelectedIndex = 0;
            cboLocTrangThai.SelectedIndex = 0;
            TaiDanhSach();
            LamMoiForm();
        }

        private void TaiDanhSach()
        {
            try
            {
                dangTai = true;
                string chucVu = cboLocChucVu.SelectedIndex <= 0 ? "" : cboLocChucVu.Text;
                string trangThai = cboLocTrangThai.SelectedIndex <= 0 ? "" : cboLocTrangThai.Text;
                dgvNhanVien.DataSource = nhanVienBLL.LayDanhSach(txtTim.Text.Trim(), chucVu, trangThai);
                dgvNhanVien.ClearSelection();
                dangTai = false;
                GiaoDien.DatTrangThai(this, "Tổng: " + dgvNhanVien.Rows.Count + " nhân viên", "");
            }
            catch (Exception ex)
            {
                dangTai = false;
                ThongBao.Loi(ex);
            }
        }

        private void LamMoiForm()
        {
            try
            {
                txtMaNV.Text = nhanVienBLL.TaoMaMoi();
            }
            catch (Exception ex)
            {
                ThongBao.Loi(ex);
            }
            txtTenNV.Clear();
            cboGioiTinh.SelectedIndex = 0;
            dtpNgaySinh.Value = DateTime.Today.AddYears(-20);
            txtDienThoai.Clear();
            txtDiaChi.Clear();
            cboChucVu.SelectedIndex = -1;
            dtpNgayVaoLam.Value = DateTime.Today;
            cboTrangThai.SelectedIndex = 0;
            cboTrangThai.Enabled = false;    
            dgvNhanVien.ClearSelection();
            txtTenNV.Focus();
        }

        private void dgvNhanVien_SelectionChanged(object sender, EventArgs e)
        {
            if (dangTai || dgvNhanVien.CurrentRow == null || !dgvNhanVien.CurrentRow.Selected) return;
            try
            {
                NhanVienDTO nv = nhanVienBLL.LayTheoMa(dgvNhanVien.CurrentRow.Cells["colMaNV"].Value.ToString());
                txtMaNV.Text = nv.MaNV;
                txtTenNV.Text = nv.TenNV;
                cboGioiTinh.Text = nv.GioiTinh;
                dtpNgaySinh.Value = nv.NgaySinh;
                txtDienThoai.Text = nv.DienThoai;
                txtDiaChi.Text = nv.DiaChi;
                cboChucVu.Text = nv.ChucVu;
                dtpNgayVaoLam.Value = nv.NgayVaoLam;
                cboTrangThai.Text = nv.TrangThai;
                cboTrangThai.Enabled = true;
                GiaoDien.DatTrangThai(this, "Tổng: " + dgvNhanVien.Rows.Count + " nhân viên", "Đang chọn: " + nv.MaNV + " – " + nv.TenNV);
            }
            catch (Exception ex)
            {
                ThongBao.Loi(ex);
            }
        }

        private void dgvNhanVien_CellFormatting(object sender, DataGridViewCellFormattingEventArgs e)
        {
          
            if (e.RowIndex >= 0 && dgvNhanVien.Rows[e.RowIndex].Cells["colTrangThai"].Value?.ToString() == "Nghỉ việc")
                e.CellStyle.ForeColor = System.Drawing.Color.Gray;
        }

        private NhanVienDTO LayDuLieuNhap()
        {
            return new NhanVienDTO(txtMaNV.Text, txtTenNV.Text, cboGioiTinh.Text, dtpNgaySinh.Value.Date,
                txtDienThoai.Text, txtDiaChi.Text, cboChucVu.SelectedIndex < 0 ? "" : cboChucVu.Text,
                dtpNgayVaoLam.Value.Date, cboTrangThai.Text);
        }

        private void btnThem_Click(object sender, EventArgs e)
        {
            try
            {
                NhanVienDTO nv = LayDuLieuNhap();
                nhanVienBLL.Them(nv);
                ThongBao.ThanhCong("Thêm nhân viên thành công. Mã nhân viên: " + nv.MaNV + ".");
                TaiDanhSach();
                LamMoiForm();
            }
            catch (Exception ex)
            {
                ThongBao.Loi(ex);
            }
        }

        private void btnSua_Click(object sender, EventArgs e)
        {
            if (dgvNhanVien.CurrentRow == null || !dgvNhanVien.CurrentRow.Selected)
            {
                ThongBao.CanhBao("Vui lòng chọn một nhân viên trong danh sách.");
                return;
            }
            try
            {
                nhanVienBLL.Sua(LayDuLieuNhap());
                ThongBao.ThanhCong("Cập nhật nhân viên thành công.");
                TaiDanhSach();
            }
            catch (Exception ex)
            {
                ThongBao.Loi(ex);
            }
        }

        private void btnNghiViec_Click(object sender, EventArgs e)
        {
            if (dgvNhanVien.CurrentRow == null || !dgvNhanVien.CurrentRow.Selected)
            {
                ThongBao.CanhBao("Vui lòng chọn một nhân viên trong danh sách.");
                return;
            }
            if (!ThongBao.XacNhan("Chuyển nhân viên " + txtTenNV.Text + " sang trạng thái Nghỉ việc?\n" +
                                  "Nếu nhân viên có tài khoản, hãy khóa tài khoản ở màn hình Tài khoản."))
                return;
            try
            {
                nhanVienBLL.ChoNghiViec(txtMaNV.Text);
                ThongBao.ThanhCong("Đã chuyển nhân viên sang trạng thái Nghỉ việc.");
                TaiDanhSach();
                LamMoiForm();
            }
            catch (Exception ex)
            {
                ThongBao.Loi(ex);
            }
        }

        private void btnLamMoi_Click(object sender, EventArgs e)
        {
            txtTim.Clear();
            cboLocChucVu.SelectedIndex = 0;
            cboLocTrangThai.SelectedIndex = 0;
            TaiDanhSach();
            LamMoiForm();
        }

        private void btnTim_Click(object sender, EventArgs e)
        {
            TaiDanhSach();
        }
    }
}

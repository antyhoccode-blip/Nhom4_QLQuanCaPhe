using System;
using System.Windows.Forms;
using QLQuanCaPhe.BLL;

namespace QLQuanCaPhe.GUI
{
   
    public partial class FrmTaiKhoan : Form
    {
        private TaiKhoanBLL taiKhoanBLL = new TaiKhoanBLL();
        private string tenDangChon;
        private bool dangTai;

        public FrmTaiKhoan()
        {
            InitializeComponent();
            GiaoDien.NutXanh(btnCapTaiKhoan, btnLamMoi);
            GiaoDien.DinhDangLuoi(dgvTaiKhoan);
        }

        private void FrmTaiKhoan_Load(object sender, EventArgs e)
        {
            cboLocTrangThai.SelectedIndex = 0;
            TaiNhanVien();
            TaiDanhSach();
        }

        private void TaiNhanVien()
        {
            try
            {
                cboNhanVien.DataSource = taiKhoanBLL.LayNhanVienChuaCoTaiKhoan();
                cboNhanVien.DisplayMember = "HienThi";
                cboNhanVien.ValueMember = "MaNV";
                cboNhanVien.SelectedIndex = -1;
            }
            catch (Exception ex)
            {
                ThongBao.Loi(ex);
            }
        }

        private void TaiDanhSach()
        {
            try
            {
                dangTai = true;
                
                int trangThai = cboLocTrangThai.SelectedIndex == 1 ? 1 : cboLocTrangThai.SelectedIndex == 2 ? 0 : -1;
                dgvTaiKhoan.DataSource = taiKhoanBLL.LayDanhSach(txtTim.Text.Trim(), trangThai);
                dgvTaiKhoan.ClearSelection();
                dangTai = false;
                tenDangChon = null;
                lblDangChon.Text = "Chưa chọn tài khoản";
                GiaoDien.DatTrangThai(this, "Tổng: " + dgvTaiKhoan.Rows.Count + " tài khoản", "");
            }
            catch (Exception ex)
            {
                dangTai = false;
                ThongBao.Loi(ex);
            }
        }

        private void dgvTaiKhoan_SelectionChanged(object sender, EventArgs e)
        {
            if (dangTai || dgvTaiKhoan.CurrentRow == null || !dgvTaiKhoan.CurrentRow.Selected) return;
            DataGridViewRow r = dgvTaiKhoan.CurrentRow;
            tenDangChon = r.Cells["colTenDangNhap"].Value.ToString();
            lblDangChon.Text = tenDangChon + " – " + r.Cells["colTenNV"].Value + " (" + r.Cells["colTrangThaiTK"].Value + ")";
            GiaoDien.DatTrangThai(this, "Tổng: " + dgvTaiKhoan.Rows.Count + " tài khoản", "Đang chọn: " + tenDangChon);
        }

        private void dgvTaiKhoan_CellFormatting(object sender, DataGridViewCellFormattingEventArgs e)
        {
            if (e.RowIndex < 0) return;
            if (dgvTaiKhoan.Columns[e.ColumnIndex].Name == "colTrangThaiTK")
                e.CellStyle.ForeColor = e.Value?.ToString() == "Đã khóa" ? GiaoDien.DoGach : GiaoDien.XanhDangBan;
        }

        private void btnCapTaiKhoan_Click(object sender, EventArgs e)
        {
            try
            {
                string maNV = cboNhanVien.SelectedIndex < 0 ? "" : cboNhanVien.SelectedValue.ToString();
                taiKhoanBLL.CapTaiKhoan(txtTenDangNhap.Text, maNV);
                ThongBao.ThanhCong("Cấp tài khoản thành công.");
                txtTenDangNhap.Clear();
                TaiNhanVien();
                TaiDanhSach();
            }
            catch (Exception ex)
            {
                ThongBao.Loi(ex);
            }
        }

        private void btnKhoaMoKhoa_Click(object sender, EventArgs e)
        {
            if (tenDangChon == null)
            {
                ThongBao.CanhBao("Vui lòng chọn một tài khoản trong danh sách.");
                return;
            }
            if (!ThongBao.XacNhan("Bạn có chắc chắn muốn khóa/mở khóa tài khoản này?"))
                return;
            try
            {
                bool hoatDong = taiKhoanBLL.KhoaMoKhoa(tenDangChon);
                ThongBao.ThanhCong(hoatDong ? "Đã mở khóa tài khoản." : "Đã khóa tài khoản.");
                TaiDanhSach();
            }
            catch (Exception ex)
            {
                ThongBao.Loi(ex);
            }
        }

        private void btnDatLaiMatKhau_Click(object sender, EventArgs e)
        {
            if (tenDangChon == null)
            {
                ThongBao.CanhBao("Vui lòng chọn một tài khoản trong danh sách.");
                return;
            }
            if (!ThongBao.XacNhan("Đặt lại mật khẩu cho tài khoản này về mặc định?"))
                return;
            try
            {
                taiKhoanBLL.DatLaiMatKhau(tenDangChon);
                ThongBao.ThanhCong("Đặt lại mật khẩu thành công.");
            }
            catch (Exception ex)
            {
                ThongBao.Loi(ex);
            }
        }

        private void btnLamMoi_Click(object sender, EventArgs e)
        {
            txtTim.Clear();
            txtTenDangNhap.Clear();
            cboLocTrangThai.SelectedIndex = 0;
            TaiNhanVien();
            TaiDanhSach();
        }

        private void btnTim_Click(object sender, EventArgs e)
        {
            TaiDanhSach();
        }
    }
}

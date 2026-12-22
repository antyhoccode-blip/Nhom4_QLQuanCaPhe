using System;
using System.Data;
using System.Windows.Forms;
using QLQuanCaPhe.BLL;
using QLQuanCaPhe.DTO;

namespace QLQuanCaPhe.GUI
{
    
    public partial class FrmKhachHang : Form
    {
        private KhachHangBLL khachHangBLL = new KhachHangBLL();
        private bool dangTai;

        public FrmKhachHang()
        {
            InitializeComponent();
            GiaoDien.NutXanh(btnThem, btnLamMoi);
            GiaoDien.DinhDangLuoi(dgvKhachHang);
            GiaoDien.DinhDangLuoi(dgvHoaDonKH);
        }

        private void FrmKhachHang_Load(object sender, EventArgs e)
        {
            cboSapXep.SelectedIndex = 0;
            TaiDanhSach(null);
            LamMoiForm();
        }

        
        private void TaiDanhSach(string maChon)
        {
            try
            {
                dangTai = true;
                DataTable dt = khachHangBLL.LayDanhSach(txtTim.Text, cboSapXep.SelectedIndex);
                dgvKhachHang.DataSource = dt;
                dgvKhachHang.ClearSelection();
                dangTai = false;
                GiaoDien.DatTrangThai(this, "Tổng: " + dt.Rows.Count + " khách hàng thành viên", "");
                if (maChon != null)
                    foreach (DataGridViewRow r in dgvKhachHang.Rows)
                        if (r.Cells["colMaKH"].Value.ToString() == maChon)
                        {
                            dgvKhachHang.CurrentCell = r.Cells["colTenKH"];
                            r.Selected = true;
                            break;
                        }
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
                txtMaKH.Text = khachHangBLL.TaoMaMoi();
            }
            catch (Exception ex)
            {
                ThongBao.Loi(ex);
            }
            txtTenKH.Clear();
            txtDienThoai.Clear();
            lblDiem.Text = "0";
            lblNgayDangKy.Text = "Ngày đăng ký: hôm nay";
            lblHoaDonGanDay.Text = "Hóa đơn gần đây của khách";
            dgvHoaDonKH.DataSource = null;
            dgvKhachHang.ClearSelection();
        }

        private void dgvKhachHang_SelectionChanged(object sender, EventArgs e)
        {
            if (dangTai || dgvKhachHang.CurrentRow == null || !dgvKhachHang.CurrentRow.Selected) return;
            DataGridViewRow r = dgvKhachHang.CurrentRow;
            string maKH = r.Cells["colMaKH"].Value.ToString();
            txtMaKH.Text = maKH;
            txtTenKH.Text = r.Cells["colTenKH"].Value.ToString();
            txtDienThoai.Text = r.Cells["colDienThoai"].Value.ToString();
            lblDiem.Text = GiaoDien.So(Convert.ToDecimal(r.Cells["colDiemTichLuy"].Value)) + " điểm";
            lblNgayDangKy.Text = "Ngày đăng ký: " + ((DateTime)r.Cells["colNgayDangKy"].Value).ToString("dd/MM/yyyy");
            lblHoaDonGanDay.Text = "Hóa đơn gần đây của khách " + maKH;
            try
            {
                dgvHoaDonKH.DataSource = khachHangBLL.LayHoaDonGanDay(maKH);
            }
            catch (Exception ex)
            {
                ThongBao.Loi(ex);
            }
            GiaoDien.DatTrangThai(this, "Tổng: " + dgvKhachHang.Rows.Count + " khách hàng thành viên",
                "Đang chọn: " + maKH + " – " + txtTenKH.Text);
        }

        private bool DangChonKhach()
        {
            return dgvKhachHang.CurrentRow != null && dgvKhachHang.CurrentRow.Selected;
        }

        private void btnTim_Click(object sender, EventArgs e)
        {
            TaiDanhSach(null);
            string tuKhoa = txtTim.Text.Trim();
            if (tuKhoa == "") return;
            if (dgvKhachHang.Rows.Count == 0)
            {
                ThongBao.CanhBao("Không tìm thấy khách hàng.");
                LamMoiForm();
               
                if (Char.IsDigit(tuKhoa[0]))
                    txtDienThoai.Text = tuKhoa;
                txtTenKH.Focus();
            }
            else if (dgvKhachHang.Rows.Count == 1)
            {
                dgvKhachHang.Rows[0].Selected = true;
                dgvKhachHang.CurrentCell = dgvKhachHang.Rows[0].Cells["colTenKH"];
            }
        }

        private void btnThem_Click(object sender, EventArgs e)
        {
            try
            {
                KhachHangDTO kh = new KhachHangDTO();
                kh.TenKH = txtTenKH.Text;
                kh.DienThoai = txtDienThoai.Text;
                khachHangBLL.Them(kh);
                ThongBao.ThanhCong("Đăng ký thành viên thành công. Mã khách hàng: " + kh.MaKH + ".");
                txtTim.Clear();
                TaiDanhSach(kh.MaKH);
            }
            catch (Exception ex)
            {
                ThongBao.Loi(ex);
            }
        }

        private void btnSua_Click(object sender, EventArgs e)
        {
            if (!DangChonKhach())
            {
                ThongBao.CanhBao("Vui lòng chọn một khách hàng trong danh sách.");
                return;
            }
            try
            {
                KhachHangDTO kh = new KhachHangDTO();
                kh.MaKH = txtMaKH.Text;
                kh.TenKH = txtTenKH.Text;
                kh.DienThoai = txtDienThoai.Text;
                khachHangBLL.Sua(kh);
                ThongBao.ThanhCong("Cập nhật khách hàng thành công.");
                TaiDanhSach(kh.MaKH);
            }
            catch (Exception ex)
            {
                ThongBao.Loi(ex);
            }
        }

        private void btnXoa_Click(object sender, EventArgs e)
        {
            if (!DangChonKhach())
            {
                ThongBao.CanhBao("Vui lòng chọn một khách hàng trong danh sách.");
                return;
            }
            if (!ThongBao.XacNhan("Bạn có chắc chắn muốn xóa khách hàng " + txtTenKH.Text + "?"))
                return;
            try
            {
                khachHangBLL.Xoa(txtMaKH.Text);
                ThongBao.ThanhCong("Xóa khách hàng thành công.");
                TaiDanhSach(null);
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
            TaiDanhSach(null);
            LamMoiForm();
        }
    }
}

using System;
using System.Data;
using System.Windows.Forms;
using QLQuanCaPhe.BLL;

namespace QLQuanCaPhe.GUI
{
    
    public partial class FrmNhatKy : Form
    {
        private NhatKyBLL nhatKyBLL = new NhatKyBLL();
        private NhanVienBLL nhanVienBLL = new NhanVienBLL();
        private bool dangTai;

        public FrmNhatKy()
        {
            InitializeComponent();
            GiaoDien.NutXanh(btnLamMoi);
            GiaoDien.DinhDangLuoi(dgvNhatKy);
        }

        private void FrmNhatKy_Load(object sender, EventArgs e)
        {
            try
            {
                DataTable nv = nhanVienBLL.LayDanhSach("", "", "");
                DataRow tatCa = nv.NewRow();
                tatCa["MaNV"] = "";
                tatCa["TenNV"] = "Tất cả";
                nv.Rows.InsertAt(tatCa, 0);
                cboNguoiDung.DataSource = nv;
                cboNguoiDung.DisplayMember = "TenNV";
                cboNguoiDung.ValueMember = "MaNV";

                DataTable hanhDong = nhatKyBLL.LayDanhSachHanhDong();
                DataRow tatCaHD = hanhDong.NewRow();
                tatCaHD["HanhDong"] = "Tất cả";
                hanhDong.Rows.InsertAt(tatCaHD, 0);
                cboThaoTac.DataSource = hanhDong;
                cboThaoTac.DisplayMember = "HanhDong";
            }
            catch (Exception ex)
            {
                ThongBao.Loi(ex);
            }
            DatMacDinh();
            Loc(false);
        }

        private void DatMacDinh()
        {
            dtpTuNgay.Value = DateTime.Today;
            dtpDenNgay.Value = DateTime.Today;
            if (cboNguoiDung.Items.Count > 0) cboNguoiDung.SelectedIndex = 0;
            if (cboThaoTac.Items.Count > 0) cboThaoTac.SelectedIndex = 0;
        }

        private void Loc(bool baoKhiTrong)
        {
            try
            {
                string maNV = cboNguoiDung.SelectedIndex <= 0 ? "" : cboNguoiDung.SelectedValue.ToString();
                string hanhDong = cboThaoTac.SelectedIndex <= 0 ? "" : cboThaoTac.Text;
                DataTable dt = nhatKyBLL.LayDanhSach(dtpTuNgay.Value, dtpDenNgay.Value, maNV, hanhDong);
                dangTai = true;
                dgvNhatKy.DataSource = dt;
                dangTai = false;
                XoaChiTiet();
                if (dgvNhatKy.Rows.Count > 0) dgvNhatKy_SelectionChanged(dgvNhatKy, EventArgs.Empty);
                GiaoDien.DatTrangThai(this, "Hiển thị " + dt.Rows.Count + " dòng nhật ký (" +
                    dtpTuNgay.Value.ToString("dd/MM") + " – " + dtpDenNgay.Value.ToString("dd/MM/yyyy") + ")",
                    "Chỉ Quản lý xem được màn hình này");
                if (baoKhiTrong && dt.Rows.Count == 0)
                    ThongBao.CanhBao("Không có nhật ký phù hợp.");
            }
            catch (Exception ex)
            {
                dangTai = false;
                ThongBao.Loi(ex);     
            }
        }

        private void XoaChiTiet()
        {
            lblCTThoiGian.Text = lblCTNguoiDung.Text = lblCTVaiTro.Text = lblCTHanhDong.Text = lblCTDoiTuong.Text = "—";
            txtNoiDung.Clear();
        }

        private void dgvNhatKy_SelectionChanged(object sender, EventArgs e)
        {
            if (dangTai || dgvNhatKy.CurrentRow == null) return;
            DataRowView r = (DataRowView)dgvNhatKy.CurrentRow.DataBoundItem;
            lblCTThoiGian.Text = ((DateTime)r["ThoiGian"]).ToString("dd/MM/yyyy HH:mm:ss");
            lblCTNguoiDung.Text = r["MaNV"] == DBNull.Value ? "— (chưa đăng nhập)" : r["TenNV"] + " (" + r["MaNV"] + ")";
            lblCTVaiTro.Text = r["ChucVu"] == DBNull.Value ? "—" : r["ChucVu"].ToString();
            lblCTHanhDong.Text = r["HanhDong"].ToString();
            lblCTDoiTuong.Text = r["DoiTuong"].ToString();
            txtNoiDung.Text = r["MoTa"].ToString();
        }

        private void dgvNhatKy_CellFormatting(object sender, DataGridViewCellFormattingEventArgs e)
        {
            if (e.RowIndex < 0 || dgvNhatKy.Columns[e.ColumnIndex].Name != "colHanhDong" || e.Value == null) return;
            string hd = e.Value.ToString();
            if (hd == "Đăng nhập thất bại" || hd == "Hủy hóa đơn" || hd == "Khóa tài khoản")
                e.CellStyle.ForeColor = GiaoDien.DoGach;
        }

        private void btnLoc_Click(object sender, EventArgs e)
        {
            Loc(true);
        }

        private void btnLamMoi_Click(object sender, EventArgs e)
        {
            DatMacDinh();
            Loc(false);
        }

        private void btnXuatExcel_Click(object sender, EventArgs e)
        {
            DataTable dt = dgvNhatKy.DataSource as DataTable;
            if (dt == null || dt.Rows.Count == 0)
            {
                ThongBao.CanhBao("Không có nhật ký để xuất.");
                return;
            }
            try
            {
                XuatFile.LuuCSV(dt, new string[] { "ThoiGian", "MaNV", "TenNV", "HanhDong", "DoiTuong", "MoTa" },
                    new string[] { "Thời gian", "Mã NV", "Người dùng", "Thao tác", "Đối tượng", "Nội dung" },
                    "NhatKy_" + DateTime.Today.ToString("yyyyMMdd"));
            }
            catch (Exception ex)
            {
                ThongBao.Loi(ex);
            }
        }
    }
}

using System;
using System.Data;
using System.Windows.Forms;
using QLQuanCaPhe.BLL;

namespace QLQuanCaPhe.GUI
{
    
    public partial class FrmHoaDon : Form
    {
        private HoaDonBLL hoaDonBLL = new HoaDonBLL();
        private bool dangTai;

        public FrmHoaDon()
        {
            InitializeComponent();
            GiaoDien.NutXanh(btnLamMoi);
            GiaoDien.DinhDangLuoi(dgvHoaDon);
            colChiTiet.LinkColor = GiaoDien.XanhReu;
        }

        private void FrmHoaDon_Load(object sender, EventArgs e)
        {
            DatMacDinh();
            TaiDanhSach(false);
        }

        private void DatMacDinh()
        {
            txtTim.Clear();
            dtpTuNgay.Value = DateTime.Today;
            dtpDenNgay.Value = DateTime.Today;
            cboHinhThuc.SelectedIndex = 0;
            cboTrangThai.SelectedIndex = 0;
        }

        
        private void TaiDanhSach(bool baoKhiTrong)
        {
            try
            {
                dangTai = true;
                string hinhThuc = cboHinhThuc.SelectedIndex <= 0 ? "" : cboHinhThuc.Text;
                string trangThai = cboTrangThai.SelectedIndex <= 0 ? "" : cboTrangThai.Text;
                DataTable dt = hoaDonBLL.LayDanhSach(txtTim.Text, dtpTuNgay.Value, dtpDenNgay.Value, hinhThuc, trangThai);
                dgvHoaDon.DataSource = dt;
                dangTai = false;
                decimal tong = 0;
                foreach (DataRow r in dt.Rows)
                    if (r["TrangThai"].ToString() == "Đã thanh toán") tong += (decimal)r["TongTien"];
                GiaoDien.DatTrangThai(this, "Hiển thị " + dt.Rows.Count + " hóa đơn · Đã thu: " + GiaoDien.Tien(tong), "");
                if (baoKhiTrong && dt.Rows.Count == 0)
                    ThongBao.CanhBao("Không tìm thấy hóa đơn phù hợp.");
            }
            catch (Exception ex)
            {
                dangTai = false;
                ThongBao.Loi(ex);
            }
        }

        private void dgvHoaDon_CellFormatting(object sender, DataGridViewCellFormattingEventArgs e)
        {
            if (e.RowIndex < 0 || dgvHoaDon.Columns[e.ColumnIndex].Name != "colTrangThai" || e.Value == null) return;
            string tt = e.Value.ToString();
            e.CellStyle.ForeColor = tt == "Đã thanh toán" ? GiaoDien.XanhDangBan : tt == "Đã hủy" ? System.Drawing.Color.Gray : GiaoDien.DoGach;
        }

        private void dgvHoaDon_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0 && dgvHoaDon.Columns[e.ColumnIndex].Name == "colChiTiet")
                XemChiTiet(e.RowIndex);
        }

        private void dgvHoaDon_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
                XemChiTiet(e.RowIndex);
        }

        private void dgvHoaDon_SelectionChanged(object sender, EventArgs e)
        {
            if (dangTai || dgvHoaDon.CurrentRow == null) return;
            DataGridViewRow r = dgvHoaDon.CurrentRow;
            GiaoDien.DatTrangThai(this, "Hiển thị " + dgvHoaDon.Rows.Count + " hóa đơn",
                "Đang chọn: " + r.Cells["colMaHD"].Value + " – " + r.Cells["colTenKH"].Value);
        }

        private void XemChiTiet(int dong)
        {
            string maHD = dgvHoaDon.Rows[dong].Cells["colMaHD"].Value.ToString();
            FrmChiTietHoaDon frm = new FrmChiTietHoaDon(maHD);
            frm.ShowDialog();
            if (frm.DaThayDoi)
                TaiDanhSach(false);
        }

        private void btnTim_Click(object sender, EventArgs e)
        {
            TaiDanhSach(true);
        }

        private void btnLamMoi_Click(object sender, EventArgs e)
        {
            DatMacDinh();
            TaiDanhSach(false);
        }
    }
}

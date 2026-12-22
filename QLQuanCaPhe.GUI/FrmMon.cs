using System;
using System.Data;
using System.Windows.Forms;
using QLQuanCaPhe.BLL;

namespace QLQuanCaPhe.GUI
{
   
    public partial class FrmMon : Form
    {
        private MonBLL monBLL = new MonBLL();
        private LoaiMonBLL loaiMonBLL = new LoaiMonBLL();
        private bool dangTai;

        public FrmMon()
        {
            InitializeComponent();
            GiaoDien.NutXanh(btnLamMoi, btnThemMon);
            GiaoDien.DinhDangLuoi(dgvMon);
            colSua.LinkColor = GiaoDien.XanhReu;
        }

        private void FrmMon_Load(object sender, EventArgs e)
        {
            try
            {
                
                DataTable loai = loaiMonBLL.LayDanhSach("");
                DataRow tatCa = loai.NewRow();
                tatCa["MaLoai"] = "";
                tatCa["TenLoai"] = "Tất cả loại món";
                loai.Rows.InsertAt(tatCa, 0);
                cboLoaiMon.DataSource = loai;
                cboLoaiMon.DisplayMember = "TenLoai";
                cboLoaiMon.ValueMember = "MaLoai";
            }
            catch (Exception ex)
            {
                ThongBao.Loi(ex);
            }
            cboTrangThai.SelectedIndex = 0;
            TaiDanhSach();
        }

        private void TaiDanhSach()
        {
            try
            {
                dangTai = true;
                string maLoai = cboLoaiMon.SelectedValue == null ? "" : cboLoaiMon.SelectedValue.ToString();
                int trangThai = cboTrangThai.SelectedIndex == 1 ? 1 : cboTrangThai.SelectedIndex == 2 ? 0 : -1;
                DataTable dt = monBLL.LayDanhSach(txtTim.Text.Trim(), maLoai, trangThai);
                dgvMon.DataSource = dt;
                dgvMon.ClearSelection();
                dangTai = false;
                GiaoDien.DatTrangThai(this, "Hiển thị " + dt.Rows.Count + " món", "");
            }
            catch (Exception ex)
            {
                dangTai = false;
                ThongBao.Loi(ex);
            }
        }

        private void dgvMon_CellFormatting(object sender, DataGridViewCellFormattingEventArgs e)
        {
            if (e.RowIndex < 0) return;
            DataRowView dong = (DataRowView)dgvMon.Rows[e.RowIndex].DataBoundItem;
            bool dangBan = (bool)dong["TrangThai"];
            string cot = dgvMon.Columns[e.ColumnIndex].Name;
            if (cot == "colNgungBan")
                e.Value = dangBan ? "Ngừng bán" : "Bán lại";
            else if (cot == "colTrangThai")
                e.CellStyle.ForeColor = dangBan ? GiaoDien.XanhDangBan : GiaoDien.DoGach;
            else if (!dangBan && cot != "colSua")
                e.CellStyle.ForeColor = System.Drawing.Color.Gray;
        }

        private void dgvMon_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;
            string maMon = dgvMon.Rows[e.RowIndex].Cells["colMaMon"].Value.ToString();
            string cot = dgvMon.Columns[e.ColumnIndex].Name;
            if (cot == "colSua")
                MoChiTiet(maMon);
            else if (cot == "colNgungBan")
                DoiTrangThai(e.RowIndex, maMon);
        }

        private void dgvMon_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
                MoChiTiet(dgvMon.Rows[e.RowIndex].Cells["colMaMon"].Value.ToString());
        }

        private void dgvMon_SelectionChanged(object sender, EventArgs e)
        {
            if (dangTai || dgvMon.CurrentRow == null) return;
            GiaoDien.DatTrangThai(this, "Hiển thị " + dgvMon.Rows.Count + " món",
                "Đang chọn: " + dgvMon.CurrentRow.Cells["colMaMon"].Value + " – " + dgvMon.CurrentRow.Cells["colTenMon"].Value);
        }

        private void DoiTrangThai(int dong, string maMon)
        {
            DataRowView r = (DataRowView)dgvMon.Rows[dong].DataBoundItem;
            bool dangBan = (bool)r["TrangThai"];
            string tenMon = r["TenMon"].ToString();
            if (dangBan && !ThongBao.XacNhan("Ngừng bán món " + tenMon + "? Món sẽ ẩn khỏi màn hình bán hàng."))
                return;
            try
            {
                monBLL.DoiTrangThai(maMon, !dangBan);
                ThongBao.ThanhCong(dangBan ? "Ngừng bán món thành công." : "Đã mở bán lại món.");
                TaiDanhSach();
            }
            catch (Exception ex)
            {
                ThongBao.Loi(ex);
            }
        }

       
        private void MoChiTiet(string maMon)
        {
            FrmMonChiTiet frm = new FrmMonChiTiet(maMon);
            if (frm.ShowDialog() == DialogResult.OK)
                TaiDanhSach();
        }

        private void btnThemMon_Click(object sender, EventArgs e)
        {
            MoChiTiet(null);
        }

        private void btnTim_Click(object sender, EventArgs e)
        {
            TaiDanhSach();
        }

        private void btnLamMoi_Click(object sender, EventArgs e)
        {
            txtTim.Clear();
            cboLoaiMon.SelectedIndex = 0;
            cboTrangThai.SelectedIndex = 0;
            TaiDanhSach();
        }
    }
}

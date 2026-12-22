using System;
using System.Data;
using System.Drawing;
using System.Windows.Forms;
using QLQuanCaPhe.BLL;
using QLQuanCaPhe.DTO;

namespace QLQuanCaPhe.GUI
{
   
    public partial class FrmLoaiMon : Form
    {
        private LoaiMonBLL loaiMonBLL = new LoaiMonBLL();
        private bool dangTai;               
        private Font fontDam;            

        public FrmLoaiMon()
        {
            InitializeComponent();
            GiaoDien.NutXanh(btnThem, btnLamMoi);
            GiaoDien.DinhDangLuoi(dgvLoaiMon);
            colSoMon.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;
            colSoMon.HeaderCell.Style.Alignment = DataGridViewContentAlignment.MiddleRight;
            fontDam = new Font(dgvLoaiMon.Font, FontStyle.Bold);
        }

        private void FrmLoaiMon_Load(object sender, EventArgs e)
        {
            dangTai = true;
            cboLocNhom.SelectedIndex = 0;   
            dangTai = false;
            TaiDanhSach();
            LamMoiForm();
        }

        private string NhomDangLoc()
        {
            return cboLocNhom.SelectedIndex <= 0 ? "" : cboLocNhom.Text;
        }

        private void TaiDanhSach()
        {
            try
            {
                dangTai = true;
                DataTable dt = loaiMonBLL.LayDanhSach(txtTim.Text, NhomDangLoc());
                dgvLoaiMon.DataSource = dt;
                dgvLoaiMon.ClearSelection();
                dangTai = false;
                CapNhatThanhTrangThai(dt);
            }
            catch (Exception ex)
            {
                dangTai = false;
                ThongBao.Loi(ex);
            }
        }


        private void CapNhatThanhTrangThai(DataTable dt)
        {
            int doUong = 0, banh = 0;
            foreach (DataRow r in dt.Rows)
            {
                if (r["NhomLoai"].ToString() == "Bánh") banh++;
                else doUong++;
            }
            string trai = "Tổng: " + dt.Rows.Count + " loại món · Đồ uống: " + doUong + " · Bánh: " + banh;
            string phai = DangChonDong() ? "Đang chọn: " + txtMaLoai.Text + " – " + txtTenLoai.Text : "";
            GiaoDien.DatTrangThai(this, trai, phai);
        }

        private bool DangChonDong()
        {
            return dgvLoaiMon.CurrentRow != null && dgvLoaiMon.CurrentRow.Selected;
        }

        private void LamMoiForm()
        {
            try
            {
                txtMaLoai.Text = loaiMonBLL.TaoMaMoi();
            }
            catch (Exception ex)
            {
                ThongBao.Loi(ex);
            }
            txtTenLoai.Clear();
            cboNhomLoai.SelectedIndex = -1;
            dgvLoaiMon.ClearSelection();
            btnThem.Enabled = true;
            txtTenLoai.Focus();
            DataTable dt = dgvLoaiMon.DataSource as DataTable;
            if (dt != null)
                CapNhatThanhTrangThai(dt);
        }

        private void dgvLoaiMon_SelectionChanged(object sender, EventArgs e)
        {
            dgvLoaiMon.Invalidate();   
            if (dangTai || !DangChonDong()) return;
            DataGridViewRow r = dgvLoaiMon.CurrentRow;
            txtMaLoai.Text = r.Cells["colMaLoai"].Value.ToString();
            txtTenLoai.Text = r.Cells["colTenLoai"].Value.ToString();
            cboNhomLoai.Text = r.Cells["colNhomLoai"].Value.ToString();
            btnThem.Enabled = false;   
            CapNhatThanhTrangThai((DataTable)dgvLoaiMon.DataSource);
        }

       
        private void dgvLoaiMon_CellFormatting(object sender, DataGridViewCellFormattingEventArgs e)
        {
            if (e.RowIndex < 0) return;
            if (e.ColumnIndex == colNhomLoai.Index && e.Value != null)
            {
                Color mau = e.Value.ToString() == "Bánh" ? GiaoDien.DoGach : GiaoDien.XanhDangBan;
                e.CellStyle.ForeColor = mau;
                e.CellStyle.SelectionForeColor = mau;
            }
            if (dgvLoaiMon.Rows[e.RowIndex].Selected && e.ColumnIndex != colNhomLoai.Index)
                e.CellStyle.Font = fontDam;
        }

        

        private LoaiMonDTO LayDuLieuNhap()
        {
            return new LoaiMonDTO(txtMaLoai.Text, txtTenLoai.Text, cboNhomLoai.SelectedIndex < 0 ? "" : cboNhomLoai.Text);
        }

        
        private void ChonDong(string maLoai)
        {
            foreach (DataGridViewRow r in dgvLoaiMon.Rows)
            {
                if (r.Cells["colMaLoai"].Value.ToString() == maLoai)
                {
                    dgvLoaiMon.CurrentCell = r.Cells["colMaLoai"];
                    r.Selected = true;
                    return;
                }
            }
        }

        private void btnThem_Click(object sender, EventArgs e)
        {
            try
            {
                LoaiMonDTO loai = LayDuLieuNhap();
                loaiMonBLL.Them(loai);
                ThongBao.ThanhCong("Đã thêm loại món " + loai.MaLoai + " – " + loai.TenLoai + ".");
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
            if (!DangChonDong())
            {
                ThongBao.CanhBao("Vui lòng chọn một loại món trong danh sách.");
                return;
            }
            try
            {
                LoaiMonDTO loai = LayDuLieuNhap();
                loaiMonBLL.Sua(loai);
                ThongBao.ThanhCong("Cập nhật loại món thành công.");
                TaiDanhSach();
                ChonDong(loai.MaLoai);
            }
            catch (Exception ex)
            {
                ThongBao.Loi(ex);
            }
        }

        private void btnXoa_Click(object sender, EventArgs e)
        {
            if (!DangChonDong())
            {
                ThongBao.CanhBao("Vui lòng chọn một loại món trong danh sách.");
                return;
            }
            string ma = txtMaLoai.Text;
            string ten = dgvLoaiMon.CurrentRow.Cells["colTenLoai"].Value.ToString();
            if (!ThongBao.XacNhan("Bạn có chắc chắn muốn xóa loại món " + ma + " – " + ten + " không?"))
                return;
            try
            {
                loaiMonBLL.Xoa(ma, ten);
                ThongBao.ThanhCong("Đã xóa loại món " + ma + " – " + ten + ".");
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
            dangTai = true;
            cboLocNhom.SelectedIndex = 0;
            dangTai = false;
            TaiDanhSach();
            LamMoiForm();
        }

        

        private void btnTim_Click(object sender, EventArgs e)
        {
            TaiDanhSach();
        }

        private void txtTim_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                e.SuppressKeyPress = true;   
                TaiDanhSach();
            }
        }

        private void cboLocNhom_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (!dangTai)
                TaiDanhSach();
        }
    }
}

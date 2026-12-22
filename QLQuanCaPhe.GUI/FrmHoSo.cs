using System;
using System.Drawing;
using System.Windows.Forms;
using QLQuanCaPhe.BLL;
using QLQuanCaPhe.DTO;

namespace QLQuanCaPhe.GUI
{
   
    public partial class FrmHoSo : Form
    {
        private NhanVienBLL nhanVienBLL = new NhanVienBLL();
        private TaiKhoanBLL taiKhoanBLL = new TaiKhoanBLL();
        private NhanVienDTO hoSoGoc;      
        private const string ICON_HIEN = "\uE7B3";
        private const string ICON_AN = "\uED1A";
        private const int RONG_THANH_DO_MANH = 260;

        public FrmHoSo()
        {
            InitializeComponent();
            GiaoDien.NutXanh(btnLuu, btnHienCu, btnHienMoi, btnHienNhapLai, btnDoiMatKhau);
            CaiDatNutMat(btnHienCu, txtMatKhauCu);
            CaiDatNutMat(btnHienMoi, txtMatKhauMoi);
            CaiDatNutMat(btnHienNhapLai, txtNhapLai);
            dtpNgaySinh.MaxDate = DateTime.Today;
        }

        private void FrmHoSo_Load(object sender, EventArgs e)
        {
            TaiHoSo();
            CapNhatDieuKienMatKhau();
            GiaoDien.DatTrangThai(this, "Đăng nhập: " + PhienDangNhap.TenDangNhap + " (" + PhienDangNhap.ChucVu + ")",
                DateTime.Today.ToString("dd/MM/yyyy"));
        }

 

        private void TaiHoSo()
        {
            try
            {
                hoSoGoc = nhanVienBLL.LayTheoMa(PhienDangNhap.MaNV);
                if (hoSoGoc == null)
                {
                    ThongBao.CanhBao("Không tìm thấy hồ sơ của tài khoản đang đăng nhập.");
                    return;
                }
                HienThiKhungTaiKhoan(hoSoGoc);
                HienThiThongTin(hoSoGoc);
            }
            catch (Exception ex)
            {
                ThongBao.Loi(ex);
            }
        }

       
        private void HienThiKhungTaiKhoan(NhanVienDTO nv)
        {
            lblAvatar.Text = GiaoDien.ChuCaiDau(nv.TenNV);
            lblTenNV.Text = nv.TenNV;
            lblChucVuTag.Text = nv.ChucVu;
           
            int rong = TextRenderer.MeasureText(nv.ChucVu, lblChucVuTag.Font).Width + 24;
            lblChucVuTag.Width = rong;
            lblChucVuTag.Left = (grpTaiKhoan.ClientSize.Width - rong) / 2;
            lblMaNV.Text = nv.MaNV;
            lblTenDangNhap.Text = PhienDangNhap.TenDangNhap;
            lblNgayVaoLam.Text = nv.NgayVaoLam.ToString("dd/MM/yyyy");
        }


        private void HienThiThongTin(NhanVienDTO nv)
        {
            txtTenNV.Text = nv.TenNV;
            cboGioiTinh.Text = nv.GioiTinh;
            dtpNgaySinh.Value = nv.NgaySinh > dtpNgaySinh.MaxDate ? dtpNgaySinh.MaxDate : nv.NgaySinh;
            txtDienThoai.Text = nv.DienThoai;
            txtDiaChi.Text = nv.DiaChi;
            txtTenDangNhap.Text = PhienDangNhap.TenDangNhap;
            txtVaiTro.Text = nv.ChucVu;
        }

        private void btnLuu_Click(object sender, EventArgs e)
        {
            NhanVienDTO nv = new NhanVienDTO();
            nv.MaNV = PhienDangNhap.MaNV;
            nv.TenNV = txtTenNV.Text;
            nv.GioiTinh = cboGioiTinh.SelectedIndex < 0 ? "" : cboGioiTinh.Text;
            nv.NgaySinh = dtpNgaySinh.Value.Date;
            nv.DienThoai = txtDienThoai.Text;
            nv.DiaChi = txtDiaChi.Text;
            try
            {
                if (!nhanVienBLL.CapNhatHoSo(nv))
                {
                    ThongBao.CanhBao("Không có thông tin nào thay đổi.");
                    return;
                }
                ThongBao.ThanhCong("Đã lưu hồ sơ cá nhân.");
                TaiHoSo();
                
                FrmMain main = this.ParentForm as FrmMain;
                if (main != null)
                    main.CapNhatNguoiDung();
            }
            catch (Exception ex)
            {
                ThongBao.Loi(ex);
            }
        }

        private void btnHoanTac_Click(object sender, EventArgs e)
        {
            if (hoSoGoc != null)
                HienThiThongTin(hoSoGoc);
            txtTenNV.Focus();
        }

      
        private void txtDienThoai_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (!char.IsDigit(e.KeyChar) && !char.IsControl(e.KeyChar))
                e.Handled = true;
        }

        private void tabHoSo_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (tabHoSo.SelectedTab == tpDoiMatKhau)
                txtMatKhauCu.Focus();
            else
                txtTenNV.Focus();
        }

       
        private void CaiDatNutMat(Button nut, TextBox o)
        {
            nut.Tag = o;
            nut.Font = new Font("Segoe MDL2 Assets", 10F);
            nut.Text = ICON_HIEN;
            nut.FlatAppearance.BorderColor = GiaoDien.SuongMu;
        }

        private void btnHienMatKhau_Click(object sender, EventArgs e)
        {
            Button nut = (Button)sender;
            TextBox o = (TextBox)nut.Tag;
            o.UseSystemPasswordChar = !o.UseSystemPasswordChar;
            nut.Text = o.UseSystemPasswordChar ? ICON_HIEN : ICON_AN;
            o.Focus();
            o.SelectionStart = o.TextLength;
        }

      
        private void MatKhau_TextChanged(object sender, EventArgs e)
        {
            CapNhatDieuKienMatKhau();
        }

        private void CapNhatDieuKienMatKhau()
        {
            string cu = txtMatKhauCu.Text;
            string moi = txtMatKhauMoi.Text;
            string nhapLai = txtNhapLai.Text;

           
            DanhDau(chkDuDoDai, QuyTacMatKhau.DuDoDai(moi));
            DanhDau(chkHoaThuong, QuyTacMatKhau.CoHoaVaThuong(moi));
            DanhDau(chkChuSo, QuyTacMatKhau.CoChuSo(moi));
            DanhDau(chkKhacCu, moi.Length > 0 && cu.Length > 0 && moi != cu);

          
            int doManh = QuyTacMatKhau.DoManh(moi);
            Color mau = doManh <= 1 ? GiaoDien.DoGach : doManh == 2 ? GiaoDien.CamDat : doManh == 3 ? GiaoDien.Matcha : GiaoDien.XanhDangBan;
            pnlDoManh.Width = RONG_THANH_DO_MANH * doManh / 4;
            pnlDoManh.BackColor = mau;
            lblDoManh.Text = doManh == 0 ? "" : "Độ mạnh: " + QuyTacMatKhau.TenDoManh(doManh);
            lblDoManh.ForeColor = doManh == 3 ? GiaoDien.XanhDangBan : mau;

     
            bool khop = nhapLai.Length > 0 && nhapLai == moi;
            if (nhapLai.Length == 0)
                lblKhop.Text = "";
            else if (khop)
            {
                lblKhop.Text = "✓ Mật khẩu nhập lại đã khớp";
                lblKhop.ForeColor = GiaoDien.XanhDangBan;
            }
            else
            {
                lblKhop.Text = "▲ Mật khẩu nhập lại chưa khớp";
                lblKhop.ForeColor = GiaoDien.DoGach;
            }

            btnDoiMatKhau.Enabled = chkDuDoDai.Checked && chkHoaThuong.Checked && chkChuSo.Checked && chkKhacCu.Checked && khop;
            btnDoiMatKhau.BackColor = GiaoDien.XanhReu;
        }

        
        private void DanhDau(CheckBox chk, bool dat)
        {
            chk.Checked = dat;
            chk.ForeColor = dat ? GiaoDien.XanhReu : GiaoDien.ChuPhu;
        }

        private void btnDoiMatKhau_Click(object sender, EventArgs e)
        {
            try
            {
                taiKhoanBLL.DoiMatKhau(txtMatKhauCu.Text, txtMatKhauMoi.Text, txtNhapLai.Text);
                ThongBao.ThanhCong("Đổi mật khẩu thành công. Lần đăng nhập sau hãy dùng mật khẩu mới.");
                XoaOMatKhau();
            }
            catch (Exception ex)
            {
                ThongBao.Loi(ex);
            }
        }

        private void btnHuy_Click(object sender, EventArgs e)
        {
            XoaOMatKhau();
        }

        private void XoaOMatKhau()
        {
            txtMatKhauCu.Clear();
            txtMatKhauMoi.Clear();
            txtNhapLai.Clear();
            foreach (Button nut in new[] { btnHienCu, btnHienMoi, btnHienNhapLai })
            {
                ((TextBox)nut.Tag).UseSystemPasswordChar = true;
                nut.Text = ICON_HIEN;
            }
            CapNhatDieuKienMatKhau();
            txtMatKhauCu.Focus();
        }
    }
}

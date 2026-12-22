using System;
using System.Windows.Forms;
using System.Drawing;
using QLQuanCaPhe.BLL;

namespace QLQuanCaPhe.GUI
{
   
    public partial class FrmMain : Form
    {
        private TaiKhoanBLL taiKhoanBLL = new TaiKhoanBLL();
        private Form formHienTai;
        private Button nutDangChon;

        
        public bool DaDangXuat { get; private set; }

        public FrmMain()
        {
            InitializeComponent();
            MinimumSize = new Size(Math.Min(Px(800), Screen.FromControl(this).WorkingArea.Width),
                Math.Min(Px(460), Screen.FromControl(this).WorkingArea.Height));
            pnlNoiDung.AutoScroll = true;
            pnlNoiDung.SizeChanged += (s, e) => XepNoiDung();
            flpMenu.AutoScroll = true;
            lblTenNguoiDung.AutoSize = lblMoTa.AutoSize = lblTrangThaiTrai.AutoSize = false;
            lblTenNguoiDung.AutoEllipsis = lblMoTa.AutoEllipsis = lblXinChao.AutoEllipsis = true;
            lblTrangThaiTrai.AutoEllipsis = lblTrangThaiPhai.AutoEllipsis = true;
            Resize += (s, e) => XepKhung();
            FormClosing += (s, e) =>
            {
                if (!DaDangXuat && e.CloseReason == CloseReason.UserClosing && !DuocRoiDon())
                    e.Cancel = true;
            };
            this.WindowState = FormWindowState.Maximized;
        }

        private int Px(int n) => (int)Math.Round(n * DeviceDpi / 96.0);

        private bool DuocRoiDon()
        {
            return !(formHienTai is FrmBanHang banHang) || banHang.BoQuaMonChuaLuu();
        }

        private void XepKhung()
        {
            if (WindowState == FormWindowState.Minimized) return;
            int w = pnlSidebar.ClientSize.Width;
            int h = pnlSidebar.ClientSize.Height;
            btnDangXuat.SetBounds(Px(10), h - Px(43), w - Px(20), Px(34));
            pnlNguoiDung.SetBounds(0, h - Px(101), w, Px(53));
            lblTenNguoiDung.Size = new Size(w - lblTenNguoiDung.Left - Px(4), Px(21));
            pnlKe2.Top = h - Px(106);
            flpMenu.Height = Math.Max(Px(80), pnlKe2.Top - flpMenu.Top - Px(4));
            int dem = 0;
            foreach (Control c in flpMenu.Controls)
                if (c is Button && c.Visible) dem++;
            int cao = Math.Clamp((flpMenu.Height - Px(88)) / Math.Max(1, dem), Px(30), Px(44));
            bool cuon = dem * cao + Px(88) > flpMenu.Height;
            flpMenu.SuspendLayout();
            foreach (Control c in flpMenu.Controls)
                if (c is Button)
                    c.Size = new Size(w - c.Margin.Horizontal - (cuon ? SystemInformation.VerticalScrollBarWidth : 0), cao);
            flpMenu.ResumeLayout(true);
            int rong = pnlHeader.ClientSize.Width;
            int phai = Math.Min(Px(360), rong / 3);
            lblXinChao.SetBounds(rong - phai - Px(14), Px(20), phai, Px(24));
            lblMoTa.SetBounds(Px(22), Px(38), Math.Max(1, lblXinChao.Left - Px(28)), Px(23));
            lblTrangThaiTrai.SetBounds(Px(10), Px(4), Math.Max(1, rong / 2 - Px(14)), Px(22));
            lblTrangThaiPhai.SetBounds(rong / 2, Px(4), Math.Max(1, rong / 2 - Px(10)), Px(22));
        }

        private bool dangXep;
        private void XepNoiDung()
        {
            if (dangXep || formHienTai == null || formHienTai.IsDisposed || WindowState == FormWindowState.Minimized) return;
            dangXep = true;
            try
            {
                bool banHang = formHienTai is FrmBanHang;
                int minW = Px(banHang ? 980 : 1100);
                int minH = Px(banHang ? 480 : 557);
                int w = pnlNoiDung.Width, h = pnlNoiDung.Height;
                int doc = SystemInformation.VerticalScrollBarWidth;
                int ngang = SystemInformation.HorizontalScrollBarHeight;
                if (w < minW) h -= ngang;
                if (h < minH) w -= doc;
                if (w < minW) h = pnlNoiDung.Height - ngang;
                formHienTai.Size = new Size(Math.Max(minW, w), Math.Max(minH, h));
            }
            finally { dangXep = false; }
        }

        private bool LaQuanLy()
        {
            return PhienDangNhap.ChucVu == PhanQuyen.QUAN_LY;
        }

        private void FrmMain_Shown(object sender, EventArgs e)
        {
            CapNhatNguoiDung();
            PhanQuyenMenu();
            XepKhung();
            Timer kiemTra = new Timer();
            kiemTra.Interval = 15000;
            kiemTra.Tick += KiemTraPhien;
            FormClosed += (s, args) => kiemTra.Dispose();
            kiemTra.Start();

            
            if (LaQuanLy()) btnTongQuan_Click(btnTongQuan, EventArgs.Empty);
            else btnBanHang_Click(btnBanHang, EventArgs.Empty);
        }

        private void KiemTraPhien(object sender, EventArgs e)
        {
            string lyDo = "Tài khoản hoặc chức vụ đã thay đổi. Vui lòng đăng nhập lại.";
            try
            {
                if (PhanQuyen.PhienHopLe()) return;
            }
            catch (Exception)
            {
                lyDo = "Không kiểm tra được tài khoản. Hãy kiểm tra kết nối SQL Server và đăng nhập lại.";
            }
            ((Timer)sender).Stop();
            taiKhoanBLL.DangXuat();
            DaDangXuat = true;
            for (int i = Application.OpenForms.Count - 1; i >= 0; i--)
            {
                Form form = Application.OpenForms[i];
                if (form.Modal) form.Close();
            }
            ThongBao.CanhBao(lyDo);
            Close();
        }

        private void btnTongQuan_Click(object sender, EventArgs e)
        {
            FormMain trang = new FormMain();
            trang.GanLoiTat(trang.btnBanHang, btnBanHang);
            trang.GanLoiTat(trang.btnBan, btnBan);
            trang.GanLoiTat(trang.btnHoaDon, btnHoaDon);
            trang.GanLoiTat(trang.btnThucDon, btnThucDon);
            trang.GanLoiTat(trang.btnTaiKhoan, btnTaiKhoan);
            trang.GanLoiTat(trang.btnThongKe, btnThongKe);
            MoForm(trang, "TỔNG QUAN HỆ THỐNG", lblXinChao.Text, btnTongQuan);
        }

       
        private void PhanQuyenMenu()
        {
           
            btnTongQuan.Visible = LaQuanLy();
            btnBanHang.Visible = PhanQuyen.CoQuyen(PhanQuyen.BAN_HANG);
            btnDatBan.Visible = LaQuanLy();
            btnHoaDon.Visible = PhanQuyen.CoQuyen(PhanQuyen.HOA_DON);
            btnThucDon.Visible = PhanQuyen.CoQuyen(PhanQuyen.DANH_MUC);
            btnLoaiMon.Visible = PhanQuyen.CoQuyen(PhanQuyen.DANH_MUC);
            btnBan.Visible = PhanQuyen.CoQuyen(PhanQuyen.BAN);
            btnKhachHang.Visible = PhanQuyen.CoQuyen(PhanQuyen.KHACH_HANG);
            btnNhanVien.Visible = PhanQuyen.CoQuyen(PhanQuyen.QUAN_TRI);
            btnTaiKhoan.Visible = PhanQuyen.CoQuyen(PhanQuyen.QUAN_TRI);
            btnNhatKy.Visible = PhanQuyen.CoQuyen(PhanQuyen.QUAN_TRI);
            btnThongKe.Visible = PhanQuyen.CoQuyen(PhanQuyen.QUAN_TRI);

            lblNhomBanHang.Visible = btnBanHang.Visible || btnHoaDon.Visible;
            lblNhomDanhMuc.Visible = btnThucDon.Visible || btnLoaiMon.Visible || btnBan.Visible || btnKhachHang.Visible;
            lblNhomQuanTri.Visible = btnNhanVien.Visible;
        }

        
        public void CapNhatNguoiDung()
        {
            lblTenNguoiDung.Text = PhienDangNhap.TenNV;
            lnkHoSo.Text = PhienDangNhap.ChucVu + " · Hồ sơ";
            lblAvatar.Text = GiaoDien.ChuCaiDau(PhienDangNhap.TenNV);
            lblXinChao.Text = "Xin chào, " + PhienDangNhap.TenNV + " (" + PhienDangNhap.ChucVu + ")";
        }

       
        private void MoForm(Form form, string tieuDe, string moTa, Button nut)
        {
            if (!DuocRoiDon())
            {
                form.Dispose();
                return;
            }
            if (formHienTai != null)
            {
                formHienTai.Close();
                formHienTai.Dispose();
            }
            formHienTai = form;
            
            if (!(form is FrmBanHang) && !(form is FrmLoaiMon) && !(form is FrmHoSo))
                GiaoDien.CoGian(form);
            form.TopLevel = false;
            form.FormBorderStyle = FormBorderStyle.None;
            pnlNoiDung.AutoScrollPosition = Point.Empty;
            form.Dock = DockStyle.None;
            form.Location = Point.Empty;
            form.Margin = System.Windows.Forms.Padding.Empty;
            pnlNoiDung.Controls.Add(form);
            XepNoiDung();

            
            lblXinChao.Visible = LaQuanLy() && !(form is FormMain);
            lblMoTa.Visible = LaQuanLy();
            lblTieuDe.Top = Px(LaQuanLy() ? 8 : 14);
            lblTieuDe.Text = tieuDe;
            lblMoTa.Text = moTa;
            this.Text = "Sương Café – " + form.Text;
            DatTrangThai(form.Text, "");
            DanhDauMenu(nut);
            pnlNguoiDung.BackColor = form is FrmHoSo ? GiaoDien.NenMenuChon : GiaoDien.XanhReu;
            form.Show();
            XepNoiDung();
        }

        private void DanhDauMenu(Button nut)
        {
            if (nutDangChon != null)
            {
                nutDangChon.BackColor = GiaoDien.XanhReu;
                nutDangChon.ForeColor = Color.White;
                nutDangChon.Font = new System.Drawing.Font(nutDangChon.Font, System.Drawing.FontStyle.Regular);
            }
            nutDangChon = nut;
            if (nut == null) return;
            nut.BackColor = GiaoDien.NenMenuChon;
            nut.ForeColor = System.Drawing.Color.White;
            nut.Font = new System.Drawing.Font(nut.Font, System.Drawing.FontStyle.Bold);
            flpMenu.ScrollControlIntoView(nut);
        }

        
        public void DatTrangThai(string trai, string phai)
        {
            lblTrangThaiTrai.Text = trai;
            lblTrangThaiPhai.Text = phai;
        }

        private void btnBanHang_Click(object sender, EventArgs e)
        {
            MoForm(new FrmBanHang(), "BÁN HÀNG", "Tại chỗ: chọn bàn rồi gọi món · Mang đi: gọi món ngay", btnBanHang);
        }

        private void btnDatBan_Click(object sender, EventArgs e)
        {
            using (FrmDatBan frm = new FrmDatBan())
                frm.ShowDialog(this);
            if (formHienTai is FrmBanHang banHang) banHang.LamMoiBan();
            if (formHienTai is FrmBan ban) ban.LamMoiBan();
        }

        private void btnHoaDon_Click(object sender, EventArgs e)
        {
            MoForm(new FrmHoaDon(), "QUẢN LÝ HÓA ĐƠN", "Tra cứu, xem chi tiết, in lại và hủy hóa đơn", btnHoaDon);
        }

        private void btnThucDon_Click(object sender, EventArgs e)
        {
            MoForm(new FrmMon(), "QUẢN LÝ THỰC ĐƠN", "Thêm, sửa món và cập nhật trạng thái kinh doanh", btnThucDon);
        }

        private void btnLoaiMon_Click(object sender, EventArgs e)
        {
            MoForm(new FrmLoaiMon(), "QUẢN LÝ LOẠI MÓN", "Danh mục nhóm món trong thực đơn", btnLoaiMon);
        }

        private void btnBan_Click(object sender, EventArgs e)
        {
            MoForm(new FrmBan(), "QUẢN LÝ BÀN", "Sơ đồ bàn theo khu vực và trạng thái", btnBan);
        }

        private void btnKhachHang_Click(object sender, EventArgs e)
        {
            MoForm(new FrmKhachHang(), "KHÁCH HÀNG THÀNH VIÊN", "Tra cứu theo số điện thoại, tích điểm khi thanh toán", btnKhachHang);
        }

        private void btnNhanVien_Click(object sender, EventArgs e)
        {
            MoForm(new FrmNhanVien(), "QUẢN LÝ NHÂN VIÊN", "Hồ sơ nhân viên của quán", btnNhanVien);
        }

        private void btnTaiKhoan_Click(object sender, EventArgs e)
        {
            MoForm(new FrmTaiKhoan(), "QUẢN LÝ TÀI KHOẢN", "Cấp, khóa tài khoản và đặt lại mật khẩu", btnTaiKhoan);
        }

        private void btnNhatKy_Click(object sender, EventArgs e)
        {
            MoForm(new FrmNhatKy(), "NHẬT KÝ HOẠT ĐỘNG", "Lịch sử thao tác trên phần mềm (chỉ xem)", btnNhatKy);
        }

        private void btnThongKe_Click(object sender, EventArgs e)
        {
            MoForm(new FrmThongKe(), "THỐNG KÊ DOANH THU", "Chỉ tính hóa đơn đã thanh toán", btnThongKe);
        }

        private void lnkHoSo_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            MoForm(new FrmHoSo(), "HỒ SƠ CÁ NHÂN", "Thông tin tài khoản đang đăng nhập", null);
        }

        private void btnDangXuat_Click(object sender, EventArgs e)
        {
            if (!DuocRoiDon() || !ThongBao.XacNhan("Bạn có chắc chắn muốn đăng xuất không?"))
                return;
            taiKhoanBLL.DangXuat();
            DaDangXuat = true;
            this.Close();
        }
    }
}
